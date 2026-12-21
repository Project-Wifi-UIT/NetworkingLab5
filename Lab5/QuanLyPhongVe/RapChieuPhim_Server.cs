using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Reflection;

//JSON library
using System.Text.Json;

//API library
using System.Net.Http;
using HtmlAgilityPack;
using Microsoft.Data.Sqlite;
using Microsoft.Web.WebView2.Core;

//Namespace server
namespace Task_4
{
    public partial class RapChieuPhim_Server : Form
    {
        // Dictionary for Film price, Film room and Seat Price
        Dictionary<string, decimal> giaPhim = new Dictionary<string, decimal>();
        Dictionary<string, int[]> phongPhim = new Dictionary<string, int[]>();
        //Connection Properties (TCP variables)
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly ConcurrentDictionary<string, CinemaConnection> _ds = new();
        private readonly object _khoaVe = new();

        //Dictionary
        Dictionary<string, decimal> doanhthuPhim = new Dictionary<string, decimal>();
        private readonly Dictionary<(string Title, int Room), HashSet<string>> reservedSeats = new();
        private readonly Dictionary<Guid, PendingInvoice> invoices = new();
        private readonly Dictionary<Guid, string> staffRecipients = new();

        private sealed record PendingInvoice(TicketInvoice Invoice, CinemaConnection Recipient, CinemaConnection BookedBy, string Email, string PosterUrl, bool Paid = false, Task? QrMail = null);
        private GmailAccount? gmail;

        //API call
        private static readonly HttpClient httpClient = new();
        private static readonly Uri MoveekUrl = new Uri("https://moveek.com/dang-chieu/");
        private readonly Dictionary<string, string> posters = new(StringComparer.OrdinalIgnoreCase);
        private List<MovieSummary> currentCatalog = new();
        private readonly FilmDatabase filmDatabase = new(FilmDatabase.DefaultPath);

        private static async Task<List<MovieSummary>> LoadMoveekMoviesAsync()
        {
            // Gửi User-Agent để Moveek nhận diện ứng dụng khi tải trang phim đang chiếu.

            using var request = new HttpRequestMessage(HttpMethod.Get, MoveekUrl);
            request.Headers.UserAgent.ParseAdd("NT106-CinemaLab/1.0");

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            string html = await response.Content.ReadAsStringAsync();
            return await Task.Run(() => ExtractMoveekMovies(html));
        }

        // html là nội dung trang Moveek đã tải về. Hàm trả về danh sách tóm tắt của các phim đang chiếu.
        private static List<MovieSummary> ExtractMoveekMovies(string html)
        {
            var document = new HtmlAgilityPack.HtmlDocument();
            document.LoadHtml(html);

            // Tìm thẻ phim trong trang. Tên và poster lấy từ thẻ ảnh, còn đường dẫn lấy từ thẻ liên kết.

            var cards = document.DocumentNode.SelectNodes(
                "//a[starts-with(@href, '/phim/') and (contains(@href, '?ref=now-') or contains(@href, 'utm_medium=Now'))][.//img]");
            var movies = new List<MovieSummary>();

            if (cards is null) return movies;

            foreach (var card in cards)
            {
                var poster = card.SelectSingleNode(".//img");
                if (poster is null)
                    continue;

                string title = HtmlEntity.DeEntitize(poster.GetAttributeValue("alt", "")).Trim();
                string posterPath = HtmlEntity.DeEntitize(poster.GetAttributeValue("src", "")).Trim();
                string detailPath = HtmlEntity.DeEntitize(card.GetAttributeValue("href", ""));

                if (title.Length == 0 || posterPath.Length == 0
                    || !Uri.TryCreate(MoveekUrl, posterPath, out Uri? posterUrl)
                    || posterUrl.Scheme != Uri.UriSchemeHttps
                    || !Uri.TryCreate(MoveekUrl, detailPath, out Uri? detailUrl))
                {
                    continue;
                }
                movies.Add(new MovieSummary(
                    title,
                    posterUrl.AbsoluteUri,
                    detailUrl.GetLeftPart(UriPartial.Path)
                ));
            }

            return movies;
        }

        //API view
        // Dựng danh mục trong WebView2 từ danh sách movies lấy từ Moveek, file JSON hoặc database.
        private async Task ShowMovieCatalogAsync(IEnumerable<MovieSummary> movies)
        {
            // Mỗi poster nằm trong một liên kết tới DetailUrl nên bấm vào ảnh sẽ mở trang phim tương ứng.

            var cards = new StringBuilder();
            var catalog = movies.Where(movie => !string.IsNullOrWhiteSpace(movie?.Title))
                .DistinctBy(movie => movie.Title, StringComparer.OrdinalIgnoreCase).ToList();

            foreach (MovieSummary movie in catalog)
            {
                if (movie is null || string.IsNullOrWhiteSpace(movie.Title)
                    || !Uri.TryCreate(movie.PosterUrl, UriKind.Absolute, out Uri? poster)
                    || poster.Scheme != Uri.UriSchemeHttps)
                {
                    continue;
                }

                string title = WebUtility.HtmlEncode(movie.Title);
                string posterUrl = WebUtility.HtmlEncode(poster.AbsoluteUri);
                string detailUrl = Uri.TryCreate(movie.DetailUrl, UriKind.Absolute, out Uri? detail)
                    && detail.Scheme == Uri.UriSchemeHttps
                    && detail.Host.Equals("moveek.com", StringComparison.OrdinalIgnoreCase)
                    ? WebUtility.HtmlEncode(detail.AbsoluteUri) : posterUrl;

                cards.Append($"""
            <a href="{detailUrl}">
                <img src="{posterUrl}" alt="">
                <span>{title}</span>
            </a>
            """);
            }

            string page = $$"""
                    <!doctype html>
                    <html lang="vi">
                    <meta charset="utf-8">
                    <title>Phim đang chiếu</title>
                    <style>
                        body { font: 14px system-ui; margin: 12px; }
                        main { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; }
                        a { color: #24346b; }
                        img { display: block; width: 100%; aspect-ratio: 2 / 3; object-fit: cover; }
                    </style>
                    <main>{{(cards.Length == 0 ? "<p>Không có poster để hiển thị.</p>" : cards.ToString())}}</main>
                    </html>
                    """;

            foreach (var film in catalog)
                if (TicketEmail.ValidPoster(film.PosterUrl))
                    posters[film.Title] = film.PosterUrl;

            currentCatalog = catalog;
            desk?.RefreshChoices();
            cboCatalogFilm.DataSource = catalog;
            cboCatalogFilm.SelectedIndex = -1;
            RefreshFilmPrices();
            btnBackToCatalog.Enabled = catalog.Count > 0;
            if (cards.Length > 0 || webMovieCatalog.CoreWebView2 is not null)
            {
                await webMovieCatalog.EnsureCoreWebView2Async();
                webMovieCatalog.CoreWebView2.NavigateToString(page);
            }
        }

        private async void btnBackToCatalog_Click(object sender, EventArgs e)
        {
            await ShowMovieCatalogAsync(currentCatalog);
        }


        private void RefreshFilmPrices()
        {
            string selected = txtNewFilmName.Text.Trim();
            filmPrices.BeginUpdate();
            try
            {
                filmPrices.Items.Clear();
                var titles = giaPhim.Keys.Concat(currentCatalog.Select(movie => movie.Title))
                    .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.CurrentCultureIgnoreCase);
                foreach (string title in titles)
                {
                    string price = giaPhim.TryGetValue(title, out var value) ? value.ToString("N0") : "—";
                    var row = new ListViewItem(new[] { title, price }) { Name = title, ToolTipText = title };
                    filmPrices.Items.Add(row);
                }
            }
            finally
            {
                filmPrices.EndUpdate();
            }
            SelectFilmRow(selected);
        }

        private void SelectFilmRow(string title)
        {
            if (filmPrices.Items[title] is not ListViewItem row) return;
            filmPrices.SelectedItems.Clear();
            row.Selected = true;
            row.EnsureVisible();
        }

        private void FilmPriceSelected(object? sender, EventArgs e)
        {
            int count = filmPrices.SelectedItems.Count;
            bool multi = count > 1;
            bool wasBatch = !btnConfigureFilm.Enabled;
            bool enteringBatch = multi && !wasBatch;
            btnApplyPrices.Visible = multi;
            txtNewFilmName.Visible = !multi;
            txtPoster.Enabled = btnConfigureFilm.Enabled = !multi;
            label9.Text = "Film rooms:";
            clbFilmRooms.Enabled = true;
            if (multi)
            {
                cboCatalogFilm.SelectedIndex = -1;
                btnApplyPrices.Text = $"Áp dụng giá cho {count} phim";
                if (enteringBatch)
                {
                    txtPoster.Clear();
                    for (int i = 0; i < clbFilmRooms.Items.Count; i++)
                        clbFilmRooms.SetItemChecked(i, false);
                }
                bool needsRooms = filmPrices.SelectedItems.Cast<ListViewItem>().Any(row => !phongPhim.ContainsKey(row.Text));
                label9.Text = needsRooms ? "Phòng cho phim mới" : "Giữ phòng từng phim";
                clbFilmRooms.Enabled = needsRooms;
                return;
            }
            if (count == 0)
            {
                if (wasBatch)
                {
                    txtNewFilmName.Clear();
                    for (int i = 0; i < clbFilmRooms.Items.Count; i++)
                        clbFilmRooms.SetItemChecked(i, false);
                }
                return;
            }
            string title = filmPrices.SelectedItems[0].Text;
            cboCatalogFilm.SelectedIndex = currentCatalog.FindIndex(movie =>
                string.Equals(movie.Title, title, StringComparison.OrdinalIgnoreCase));
            txtNewFilmName.Text = title;
            txtPoster.Text = posters.GetValueOrDefault(title, "");
            // Danh sách JSON có thể chứa giá ngoài khoảng nhập mặc định.
            decimal price = giaPhim.GetValueOrDefault(title, 10000m);
            numTicketPrice.Minimum = Math.Min(10000m, price);
            numTicketPrice.Maximum = Math.Max(10_000_000m, price);
            numTicketPrice.Value = price;
            int[] rooms = phongPhim.GetValueOrDefault(title, []);
            for (int i = 0; i < clbFilmRooms.Items.Count; i++)
                clbFilmRooms.SetItemChecked(i, rooms.Contains(i + 1));
        }

        private void FocusTicketPrice()
        {
            numTicketPrice.Focus();
            numTicketPrice.Select(0, numTicketPrice.Text.Length);
        }

        private void cboCatalogFilm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboCatalogFilm.SelectedItem is MovieSummary movie)
                SelectFilmRow(movie.Title);
        }

        private void btnStaffBooking_Click(object sender, EventArgs e)
        {
            if (btnListen.Enabled || _listener?.LocalEndpoint is not IPEndPoint endpoint)
            {
                MessageBox.Show(this, "Hãy khởi động server trước khi đặt vé.");
                return;
            }

            string? selectedTitle = (cboCatalogFilm.SelectedItem as MovieSummary)?.Title;
            string? filmTitle = giaPhim.Keys.FirstOrDefault(title =>
                string.Equals(title, selectedTitle, StringComparison.OrdinalIgnoreCase));
            if (giaPhim.Count == 0 || (selectedTitle is not null && filmTitle is null))
            {
                MessageBox.Show(this, "Hãy thêm phim cùng giá vé và phòng chiếu trước khi đặt vé.");
                return;
            }

            // Form đặt vé kết nối lại qua cổng đang mở của server để dùng chung danh sách phim và ghế.

            using var picker = new Form
            {
                Text = "Chọn client nhận hóa đơn",
                ClientSize = new Size(380, 235),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };
            using var hint = new Label { Text = "Chọn địa chỉ hiển thị trên cửa sổ của khách.", Bounds = new Rectangle(12, 12, 350, 24) };
            using var clients = new ListBox { Bounds = new Rectangle(12, 40, 356, 142), DisplayMember = "Value" };
            clients.Items.AddRange(_ds.Select(pair => new KeyValuePair<string, string>(pair.Key, pair.Value.Address)).Cast<object>().ToArray());
            using var accept = new Button { Text = "Chọn", Bounds = new Rectangle(198, 193, 80, 30), DialogResult = DialogResult.OK, Enabled = false };
            using var cancel = new Button { Text = "Hủy", Bounds = new Rectangle(288, 193, 80, 30), DialogResult = DialogResult.Cancel };
            clients.SelectedIndexChanged += (_, _) => accept.Enabled = clients.SelectedIndex >= 0;
            picker.AcceptButton = accept;
            picker.CancelButton = cancel;
            picker.Controls.AddRange([hint, clients, accept, cancel]);

            if (clients.Items.Count == 0)
            {
                MessageBox.Show(this, "Hãy kết nối client của khách trước khi đặt vé.");
                return;
            }

            if (picker.ShowDialog(this) != DialogResult.OK
                || clients.SelectedItem is not KeyValuePair<string, string> recipient)
            {
                return;
            }

            Guid staffTicket = Guid.NewGuid();
            staffRecipients.Add(staffTicket, recipient.Key);
            var bookingForm = new RapChieuPhim(endpoint.Port, filmTitle, staffTicket, recipient.Value);
            bookingForm.FormClosed += (_, _) => staffRecipients.Remove(staffTicket);
            bookingForm.Show(this);
        }
        //main
        public RapChieuPhim_Server()
        {
            InitializeComponent();
            UpdateMailStatus();
            txtNewFilmName.TextChanged += (_, _) =>
            {
                string title = txtNewFilmName.Text.Trim();
                txtPoster.Text = posters.GetValueOrDefault(title, "");
                if (filmPrices.SelectedItems.Count > 0 &&
                    !string.Equals(filmPrices.SelectedItems[0].Text, title, StringComparison.OrdinalIgnoreCase))
                {
                    filmPrices.SelectedItems.Clear();
                    cboCatalogFilm.SelectedIndex = -1;
                    numTicketPrice.Minimum = 10000;
                    numTicketPrice.Maximum = 10_000_000;
                }
            };
            Shown += async (_, _) =>
            {
                try
                {
                    await LoadFilmsFromDatabaseAsync();
                }
                catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException
                    or JsonException or FormatException or WebView2RuntimeNotFoundException)
                {
                    GhiLog($"Không thể tải đầy đủ dữ liệu phim đã lưu: {ex.Message}");
                }
            };
        }



        // Listen to client part
        private async void btnListen_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535) //Check port
            {
                MessageBox.Show("Port phải từ 1 đến 65535.");
                return;
            }

            if (PreviewOnly)
            {
                var choice = MessageBox.Show(this,
                    "Chưa cấu hình email. Bạn muốn kết nối Gmail trước khi chạy Server?\n\nYes: đăng nhập Gmail.\nNo: chỉ lưu bản xem trước, không gửi thư.",
                    "Kết nối email", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (choice == DialogResult.Cancel) return;
                if (choice == DialogResult.Yes)
                {
                    ConfigureMail(this, EventArgs.Empty);
                    if (PreviewOnly) return;
                }
            }

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);

            try
            {
                _listener.Start();
                btnListen.Enabled = false;
                txtPort.Enabled = false;
                GhiLog($"Server đang lắng nghe tại cổng {port}...");
                while (!_cts.IsCancellationRequested)
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync(_cts.Token);
                    _ = CommandClientAsync(client, _cts.Token); //No awaiting to receive other client
                }
            }
            catch (OperationCanceledException) { }
            catch (SocketException ex)
            {
                MessageBox.Show("Lỗi mở cổng Server: " + ex.Message);
            }
            finally
            {
                _listener.Stop();
                if (!IsDisposed)
                {
                    btnListen.Enabled = true;
                    txtPort.Enabled = true;
                }
            }
        }

        private void GhiLog(string noiDung) //Write log function (can be error or success log)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => GhiLog(noiDung)));
                return;
            }
            txtKetQua.AppendText($"[{DateTime.Now:HH:mm:ss}] {noiDung}{Environment.NewLine}");
        }

        //Client serving function

        private async Task CommandClientAsync(TcpClient client, CancellationToken token)
        {
            string id = Guid.NewGuid().ToString();
            string diaChi = client.Client.RemoteEndPoint?.ToString() ?? id; //Connect to client and put this location into diachi
            GhiLog($"Client kết nối: {diaChi}");

            try
            {
                using (client)
                using (NetworkStream luong = client.GetStream())
                using (var doc = new StreamReader(luong, Encoding.UTF8))
                using (var ghi = new StreamWriter(luong, Encoding.UTF8) { AutoFlush = true })
                {
                    var connection = new CinemaConnection(ghi, diaChi);
                    _ds[id] = connection;
                    desk?.RefreshChoices();

                    await SendCurrentDataClientAsync(connection);

                    string? tin;
                    while ((tin = await doc.ReadLineAsync(token)) != null)
                    {
                        await ProcessAsync(tin, connection);
                    }
                }
            }
            catch (IOException) { }
            catch (OperationCanceledException) { }
            finally
            {
                if (_ds.TryRemove(id, out CinemaConnection? disconnected))
                {
                    RemoveHelp(disconnected);
                    await CancelUnpaidBookingsAsync(disconnected);
                }
                desk?.RefreshChoices();
                GhiLog($"Client đã rời: {diaChi}");
            }
        }

        // connection là client cần nhận lại toàn bộ danh sách phim và các ghế đang được giữ.
        private async Task SendCurrentDataClientAsync(CinemaConnection connection)
        {
            var messages = new List<string> { "XOA_PHIM" };
            lock (_khoaVe)
            {
                foreach (var (title, price) in giaPhim)
                    messages.Add(CinemaMessages.Encode("PHIM", new BookingFilm(title, price, phongPhim[title])));

                foreach (PendingInvoice order in invoices.Values)
                {
                    TicketInvoice invoice = order.Invoice;
                    messages.Add(CinemaMessages.Encode("GHE_DA_BAN", new BookingNotice(
                        invoice.Title, invoice.Room, invoice.Seats.Select(seat => seat.Seat).ToArray())));
                }
            }

            await connection.SendAsync(messages.ToArray());
        }

        // line gồm tên lệnh và dữ liệu JSON. sender là kết nối gửi yêu cầu đặt vé hoặc xác nhận thanh toán.
        private async Task ProcessAsync(string line, CinemaConnection sender)
        {
            int separator = line.IndexOf('|');
            if (separator < 0)
                return;

            string payload = line[(separator + 1)..];
            try
            {
                switch (line[..separator])
                {
                    case "HO_TRO":
                        var help = JsonSerializer.Deserialize<BookingHelp>(payload);
                        if (help == null || string.IsNullOrWhiteSpace(help.Customer) || !TicketEmail.ValidAddress(help.Email))
                        {
                            await sender.SendAsync("MUA_LOI|Vui lòng nhập họ tên và email hợp lệ.");
                            break;
                        }
                        helpRequests[sender] = help;
                        desk?.ShowHelp(sender, help);
                        GhiLog($"Client {sender.Address} cần hỗ trợ đặt vé. Mở Book ticket để xem.");
                        await sender.SendAsync("HO_TRO_OK|");
                        break;
                    case "MUA_VE":
                        if (JsonSerializer.Deserialize<BookingRequest>(payload) is BookingRequest request)
                        {
                            var result = await BookTicketsAsync(request, sender);
                            if (result.Error != null)
                                await sender.SendAsync("MUA_LOI|" + result.Error);
                        }
                        break;
                    case "DA_NHAN_QR":
                        StartQrMail(JsonSerializer.Deserialize<Guid>(payload), sender);
                        break;
                    case "XAC_NHAN_THANH_TOAN":
                        await ConfirmPaymentAsync(JsonSerializer.Deserialize<Guid>(payload), sender);
                        break;
                }
            }
            catch (JsonException)
            {
                await sender.SendAsync("MUA_LOI|Dữ liệu gửi lên không đúng định dạng JSON.");
            }
        }

        /// <summary>Giữ ghế, gửi hóa đơn cho khách và cập nhật ghế trên các client.</summary>
        /// <param name="request">Tên khách, phim, phòng, mã ghế và mã phiên nhân viên nếu có.</param>
        /// <param name="sender">Kết nối gửi yêu cầu. Với đặt hộ, client nhận hóa đơn được chọn từ form Server.</param>
        private async Task<(TicketInvoice? Invoice, string? Error)> BookTicketsAsync(BookingRequest request, CinemaConnection sender)
        {
            CinemaConnection recipient = sender;
            if (request.StaffTicket is Guid staffTicket
                && (!staffRecipients.TryGetValue(staffTicket, out string? recipientId)
                    || !_ds.TryGetValue(recipientId, out recipient!)))
            {
                return (null, "Client nhận hóa đơn đã ngắt kết nối.");
            }

            TicketInvoice? invoice;
            string? error;
            lock (_khoaVe)
                invoice = ReserveSeats(request, recipient, sender, out error);

            if (invoice is null)
            {
                return (null, error);
            }

            // Gửi hóa đơn cho đúng client đã chọn vì hóa đơn có tên khách và số tiền phải trả.
            if (!await recipient.SendAsync(CinemaMessages.Encode("HOA_DON", invoice)))
            {
                lock (_khoaVe)
                    ReleaseUnpaidBooking(invoice.Id);

                await Task.WhenAll(_ds.Values.Select(SendCurrentDataClientAsync));
                return (null, "Không gửi được hóa đơn. Ghế đã được mở lại.");
            }

            if (!invoices.ContainsKey(invoice.Id))
            {
                return (null, "Client đã ngắt kết nối. Ghế đã được mở lại.");
            }

            RemoveHelp(recipient);
            desk?.ShowOrder(invoices[invoice.Id]);
            GhiLog($"Đã gửi hóa đơn {invoice.Id:N} cho {invoice.Customer}: {invoice.Total:N0} đ, chờ thanh toán.");
            var notice = new BookingNotice(invoice.Title, invoice.Room, invoice.Seats.Select(seat => seat.Seat).ToArray());
            string message = CinemaMessages.Encode("CAP_NHAT_GHE", notice);
            Task[] updates = _ds.Values.Select(client => client.SendAsync(message)).ToArray();
            if (!ReferenceEquals(recipient, sender))
                await sender.SendAsync(CinemaMessages.Encode("MUA_OK", invoice));
            await Task.WhenAll(updates);
            return (invoice, null);
        }

        // Khi client nhận hóa đơn ngắt kết nối, trả lại những ghế chưa thanh toán cho phòng chiếu.
        private async Task CancelUnpaidBookingsAsync(CinemaConnection disconnected)
        {
            Guid[] cancelled;
            lock (_khoaVe)
            {
                cancelled = invoices.Values.Where(order => !order.Paid && ReferenceEquals(order.Recipient, disconnected))
                    .Select(order => order.Invoice.Id).ToArray();
                foreach (Guid invoiceId in cancelled)
                    ReleaseUnpaidBooking(invoiceId);
            }

            if (cancelled.Length > 0)
            {
                GhiLog($"Đã giải phóng ghế của {cancelled.Length} hóa đơn chưa thanh toán do client ngắt kết nối.");
                await Task.WhenAll(_ds.Values.Select(SendCurrentDataClientAsync));
            }
        }

        private void ReleaseUnpaidBooking(Guid invoiceId)
        {
            if (!invoices.TryGetValue(invoiceId, out PendingInvoice? order) || order.Paid)
                return;

            invoices.Remove(invoiceId);
            desk?.ShowOrder(order, cancelled: true);
            var key = (order.Invoice.Title, order.Invoice.Room);
            var occupied = reservedSeats[key];
            occupied.ExceptWith(order.Invoice.Seats.Select(seat => seat.Seat));
            if (occupied.Count == 0)
                reservedSeats.Remove(key);
        }

        /// <summary>Kiểm tra ghế còn trống và tính giá theo hệ số trước khi tạo hóa đơn chờ thanh toán.</summary>
        /// <param name="request">Phim, phòng và các ghế khách muốn đặt.</param>
        /// <param name="recipient">Client nhận và xác nhận hóa đơn.</param>
        /// <param name="bookedBy">Client gửi yêu cầu đặt vé và nhận kết quả thanh toán.</param>
        /// <param name="error">Thông báo cho client nếu không giữ được ghế.</param>
        private TicketInvoice? ReserveSeats(BookingRequest request, CinemaConnection recipient, CinemaConnection bookedBy, out string? error)
        {
            error = "Hãy chọn khách hàng, phim, phòng và ghế hợp lệ.";
            string? customer = request.Customer?.Trim();

            if (string.IsNullOrWhiteSpace(customer)
                || request.Title is null
                || !giaPhim.TryGetValue(request.Title, out decimal basePrice)
                || !phongPhim[request.Title].Contains(request.Room)
                || request.Seats is not { Length: > 0 } seats
                || seats.Any(seat => seat is null || !CinemaMessages.SeatFactors.ContainsKey(seat))
                || seats.Distinct().Count() != seats.Length)
            {
                return null;
            }

            if (!TicketEmail.ValidAddress(request.Email))
            {
                error = "Email nhận vé không hợp lệ.";
                return null;
            }
            if (!posters.TryGetValue(request.Title, out string? poster))
            {
                error = "Phim chưa có poster. Vui lòng cập nhật URL poster trên server.";
                return null;
            }

            var priorBookings = invoices.Values
                .Where(order => string.Equals(order.Invoice.Customer, customer, StringComparison.OrdinalIgnoreCase))
                .Select(order => order.Invoice)
                .ToList();

            if (priorBookings.Any(invoice => invoice.Room != request.Room)
                && priorBookings.Sum(invoice => invoice.Seats.Length) + seats.Length > 2)
            {
                error = "Không được mua quá 2 vé ở các phòng chiếu khác nhau.";
                return null;
            }

            var key = (request.Title, request.Room);
            if (reservedSeats.TryGetValue(key, out HashSet<string>? occupied) && seats.Any(occupied.Contains))
            {
                error = "Một hoặc nhiều ghế đã được đặt.";
                return null;
            }

            var charges = seats.Select(seat =>
            {
                decimal factor = CinemaMessages.SeatFactors[seat];
                return new SeatCharge(seat, factor, CinemaMessages.PriceForSeat(basePrice, seat));
            }).ToArray();

            var invoice = new TicketInvoice(Guid.NewGuid(), customer, request.Title, request.Room, charges);
            if (occupied is null)
                reservedSeats[key] = occupied = new HashSet<string>();
            occupied.UnionWith(seats);
            invoices.Add(invoice.Id, new PendingInvoice(invoice, recipient, bookedBy, request.Email, poster));
            error = null;
            return invoice;
        }

        /// <summary>Xác nhận thanh toán mô phỏng và ghi doanh thu cho hóa đơn.</summary>
        /// <param name="invoiceId">Mã hóa đơn mà khách vừa xác nhận.</param>
        /// <param name="sender">Kết nối xác nhận, phải trùng với client đã nhận hóa đơn.</param>
        private async Task ConfirmPaymentAsync(Guid invoiceId, CinemaConnection sender)
        {
            PendingInvoice? order;
            bool newlyPaid = false;
            lock (_khoaVe)
            {
                if (invoices.TryGetValue(invoiceId, out order) && ReferenceEquals(order.Recipient, sender))
                {
                    newlyPaid = !order.Paid;
                    if (newlyPaid)
                    {
                        invoices[invoiceId] = order with { Paid = true };
                        TicketInvoice invoice = order.Invoice;
                        doanhthuPhim[invoice.Title] = doanhthuPhim.GetValueOrDefault(invoice.Title) + invoice.Total;
                    }
                }
                else
                {
                    order = null;
                }
            }

            if (order is null)
            {
                await sender.SendAsync(CinemaMessages.Encode("THANH_TOAN_LOI",
                    new PaymentError(invoiceId, "Hóa đơn không thuộc kết nối này hoặc đã hết phiên.")));
                return;
            }

            if (newlyPaid)
                desk?.ShowOrder(invoices[invoiceId]);

            // Chỉ cộng doanh thu và ghi log lần đầu. Yêu cầu lặp lại vẫn nhận xác nhận từ server.
            if (newlyPaid)
                GhiLog($"Thanh toán mô phỏng thành công | {invoiceId:N} | {order.Invoice.Customer} | {order.Invoice.Title} | {order.Invoice.Total:N0} đ");

            string acknowledgement = CinemaMessages.Encode("THANH_TOAN_OK", invoiceId);
            await sender.SendAsync(acknowledgement);
            if (newlyPaid && !ReferenceEquals(sender, order.BookedBy))
                await order.BookedBy.SendAsync(acknowledgement);

            if (newlyPaid)
                await SendTicketMailAsync(order, TicketMailKind.Receipt);
        }

        private void StartQrMail(Guid id, CinemaConnection sender)
        {
            lock (_khoaVe)
            {
                if (!invoices.TryGetValue(id, out var order) || order.Paid || order.QrMail != null
                    || !ReferenceEquals(order.Recipient, sender)) return;

                // Ghi nhận lần gửi đầu tiên trước khi nhường luồng cho tác vụ SMTP.
                invoices[id] = order with { QrMail = SendTicketMailAsync(order, TicketMailKind.Qr) };
            }
        }

        private async Task SendTicketMailAsync(PendingInvoice order, TicketMailKind kind)
        {
            var account = gmail;
            string label = kind == TicketMailKind.Qr ? "QR" : "Biên lai";
            string prefix = $"{label} | {order.Invoice.Id:N}";
            await Task.Yield();
            try
            {
                if (kind == TicketMailKind.Receipt && order.QrMail != null)
                    await order.QrMail;
                string result = await TicketEmail.SendAsync(order.Invoice, order.Email, order.PosterUrl, kind, account);
                GhiLog($"{prefix} | {result}");
            }
            catch (Exception ex)
            {
                GhiLog($"{prefix} | Không gửi được thư. {TicketEmail.Explain(ex)}");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _listener?.Stop();
            base.OnFormClosing(e);
        }

        // Input film button
        private async void btnAddFilm_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Đọc danh sách phim",
                Filter = "JSON files (*.json)|*.json",
                FileName = "movie-catalog.json"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                // Phim cần giá vé gốc và ít nhất một phòng chiếu để xuất hiện trong danh sách đặt vé.
                var movies = ReadFilmList(await File.ReadAllTextAsync(dialog.FileName));
                if (reservedSeats.Count > 0 && movies.Any(movie => movie.BasePrice.HasValue))
                {
                    MessageBox.Show(this, "Phiên hiện tại đã có vé. Hãy mở phiên mới để thay danh sách phim bán vé.");
                    return;
                }

                var bookableFilms = movies.Where(movie => movie.BasePrice.HasValue).ToArray();
                if (bookableFilms.Length > 0)
                {
                    giaPhim = bookableFilms.ToDictionary(movie => movie.Title, movie => movie.BasePrice!.Value);
                    phongPhim = bookableFilms.ToDictionary(movie => movie.Title, movie => movie.Rooms!);
                    desk?.RefreshChoices();
                    await Task.WhenAll(_ds.Values.Select(SendCurrentDataClientAsync));
                }

                await ShowMovieCatalogAsync(movies);

                MessageBox.Show(this, bookableFilms.Length > 0
                    ? $"Đã đọc {bookableFilms.Length} phim có thể đặt vé."
                    : "Đã đọc danh mục phim. Hãy thêm giá vé và phòng chiếu để bán vé.");
            }
            catch (JsonException ex)
            {
                MessageBox.Show(this, $"Danh sách phim JSON không hợp lệ: {ex.Message}");
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"Không thể đọc file: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"Không có quyền đọc file: {ex.Message}");
            }
            catch (WebView2RuntimeNotFoundException)
            {
                MessageBox.Show(this, "Đã đọc JSON. Cần Microsoft Edge WebView2 Runtime để hiển thị poster.");
            }
        }

        // json là nội dung file phim. Kiểm tra tên trùng, giá và phòng trước khi dùng dữ liệu.
        private static MovieSummary[] ReadFilmList(string json)
        {
            var movies = JsonSerializer.Deserialize<MovieSummary[]>(json)
                ?? throw new JsonException("Cần một mảng phim.");
            var titles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (movies.Length == 0)
                throw new JsonException("Danh sách phim trống.");

            for (int index = 0; index < movies.Length; index++)
            {
                MovieSummary? movie = movies[index];
                if (string.IsNullOrWhiteSpace(movie?.Title))
                    throw new JsonException("Tên phim không được trống.");

                string title = movie.Title.Trim();
                if (!titles.Add(title))
                    throw new JsonException($"Tên phim bị trùng: {title}");

                if ((movie.BasePrice.HasValue || movie.Rooms is not null)
                    && (movie.BasePrice is not (> 0m and <= 1_000_000_000m)
                        || movie.Rooms is not { Length: > 0 }
                        || movie.Rooms.Any(room => room is < 1 or > 3)
                        || movie.Rooms.Distinct().Count() != movie.Rooms.Length))
                {
                    throw new JsonException($"Giá vé hoặc phòng chiếu không hợp lệ: {title}");
                }

                movies[index] = movie with { Title = title };
            }

            return movies;
        }

        private async void btnAddFilmInfo_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Nhập danh sách phim JSON vào database",
                Filter = "JSON files (*.json)|*.json",
                FileName = "movie-catalog.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            btnAddFilmInfo.Enabled = false;
            try
            {
                await ImportFilmFileIntoDatabaseAsync(dialog.FileName);
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show(this, $"Không thể nhập danh sách phim: {ex.Message}");
            }
            catch (WebView2RuntimeNotFoundException)
            {
                MessageBox.Show(this, "Đã lưu phim vào database. Cần WebView2 Runtime để hiển thị poster.");
            }
            finally
            {
                btnAddFilmInfo.Enabled = true;
            }
        }

        // fileName là đường dẫn file JSON đã chọn. Sau khi lưu, tải lại danh mục để cập nhật form và client.
        private async Task ImportFilmFileIntoDatabaseAsync(string fileName)
        {
            var movies = ReadFilmList(await File.ReadAllTextAsync(fileName));
            if (reservedSeats.Count > 0 && movies.Any(movie => movie.BasePrice.HasValue))
            {
                MessageBox.Show(this, "Phiên hiện tại đã có vé. Hãy mở phiên mới để cập nhật giá hoặc phòng từ JSON.");
                return;
            }

            filmDatabase.Save(movies);
            GhiLog($"Đã nhập {movies.Length} phim vào database: {FilmDatabase.DefaultPath}");
            await LoadFilmsFromDatabaseAsync();
        }

        // Tải phim đã lưu vào danh mục. Các phim đủ giá và phòng cũng được đưa vào danh sách đặt vé.
        private async Task LoadFilmsFromDatabaseAsync()
        {
            var movies = filmDatabase.Load();
            if (movies.Length == 0)
                return;

            foreach (MovieSummary movie in movies)
            {
                if (movie.BasePrice is not decimal price || movie.Rooms is null)
                    continue;

                string? existing = giaPhim.Keys.FirstOrDefault(title =>
                    string.Equals(title, movie.Title, StringComparison.OrdinalIgnoreCase));
                string title = existing ?? movie.Title;
                giaPhim[title] = price;
                phongPhim[title] = movie.Rooms;
            }

            await Task.WhenAll(_ds.Values.Select(SendCurrentDataClientAsync));
            await ShowMovieCatalogAsync(movies.Concat(currentCatalog));
        }

        private void ApplySelectedPrices(object? sender, EventArgs e)
        {
            if (reservedSeats.Count > 0)
            {
                MessageBox.Show(this, "Phiên đã có vé. Hãy mở phiên mới để cập nhật giá.");
                return;
            }

            var rows = filmPrices.SelectedItems.Cast<ListViewItem>().ToArray();
            if (rows.Length < 2) return;
            decimal price = numTicketPrice.Value;
            int[] newRooms = clbFilmRooms.CheckedIndices.Cast<int>().Select(index => index + 1).ToArray();
            var changes = new List<MovieSummary>();
            foreach (var row in rows)
            {
                string title = row.Text;
                string poster = posters.GetValueOrDefault(title, "");
                if (!TicketEmail.ValidPoster(poster))
                {
                    MessageBox.Show(this, $"Chưa lưu giá. Hãy bổ sung poster HTTPS cho {title}.");
                    return;
                }
                int[] rooms = phongPhim.GetValueOrDefault(title, newRooms);
                if (rooms.Length == 0)
                {
                    MessageBox.Show(this, "Chọn ít nhất một phòng cho các phim chưa có phòng.");
                    return;
                }
                var film = currentCatalog.FirstOrDefault(movie =>
                    string.Equals(movie.Title, title, StringComparison.OrdinalIgnoreCase));
                changes.Add(new MovieSummary(title, poster, film?.DetailUrl ?? "", price, rooms));
            }

            try
            {
                filmDatabase.Save(changes);
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Không thể lưu giá vé: {ex.Message}");
                return;
            }

            foreach (var film in changes)
            {
                giaPhim[film.Title] = price;
                phongPhim[film.Title] = film.Rooms!;
            }
            foreach (var row in rows)
                row.SubItems[1].Text = price.ToString("N0");
            FilmPriceSelected(null, EventArgs.Empty);
            desk?.RefreshChoices();
            foreach (var connection in _ds.Values)
                _ = SendCurrentDataClientAsync(connection);
            GhiLog($"Đã lưu giá {price:N0} đ cho {rows.Length} phim.");
        }

        private void btnConfigureFilm_Click(object sender, EventArgs e)
        {
            if (reservedSeats.Count > 0)
            {
                MessageBox.Show("Đã có vé được bán. Không thể thêm phim trong phiên này.");
                return;
            }

            string tenPhim = txtNewFilmName.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenPhim))
            {
                MessageBox.Show("Vui lòng nhập tên phim.");
                return;
            }

            if (tenPhim.Contains("\r") || tenPhim.Contains("\n"))
            {
                MessageBox.Show("Tên phim phải nằm trên một dòng.");
                return;
            }

            string poster = txtPoster.Text.Trim();
            if (!TicketEmail.ValidPoster(poster))
            {
                MessageBox.Show(this, "Nhập URL poster HTTPS cho phim.");
                return;
            }

            decimal gia = numTicketPrice.Value;

            if (gia <= 0)
            {
                MessageBox.Show("Giá vé phải lớn hơn 0.");
                return;
            }

            if (clbFilmRooms.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một phòng chiếu.");
                return;
            }

            List<int> cacPhong = new List<int>();

            foreach (object item in clbFilmRooms.CheckedItems)
            {
                int Phong;

                if (!int.TryParse(item.ToString(), out Phong)
                        || Phong < 1 || Phong > 3)
                {
                    MessageBox.Show("Phòng chiếu phải là 1, 2 hoặc 3.");
                    return;
                }

                if (!cacPhong.Contains(Phong))
                {
                    cacPhong.Add(Phong);
                }
            }

            cacPhong.Sort();
            string bookingTitle = giaPhim.Keys.FirstOrDefault(title =>
                string.Equals(title, tenPhim, StringComparison.OrdinalIgnoreCase)) ?? tenPhim;
            int[] rooms = cacPhong.ToArray();
            var movie = currentCatalog.FirstOrDefault(film =>
                string.Equals(film.Title, tenPhim, StringComparison.OrdinalIgnoreCase))
                ?? new MovieSummary(bookingTitle, "", "");
            try
            {
                filmDatabase.Save([movie with { BasePrice = gia, Rooms = rooms, PosterUrl = poster }]);
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Không thể lưu giá vé và phòng chiếu: {ex.Message}");
                return;
            }

            posters[bookingTitle] = poster;
            giaPhim[bookingTitle] = gia;
            phongPhim[bookingTitle] = rooms;
            desk?.RefreshChoices();

            foreach (CinemaConnection connection in _ds.Values)
                _ = SendCurrentDataClientAsync(connection);

            RefreshFilmPrices();
            GhiLog($"Đã lưu {bookingTitle} • {gia:N0} đ • Phòng {string.Join(", ", rooms)}");
        }

        private void btnSaveFilms_Click(object sender, EventArgs e)
        {
            if (giaPhim.Count == 0 && currentCatalog.Count == 0)
            {
                MessageBox.Show(this, "Hãy thêm phim trước khi lưu.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Lưu danh sách phim",
                Filter = "JSON files (*.json)|*.json",
                FileName = "movie-catalog.json",
                DefaultExt = "json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var films = currentCatalog.ToDictionary(movie => movie.Title,
                    movie => movie with { BasePrice = null, Rooms = null }, StringComparer.OrdinalIgnoreCase);
                foreach (var (title, price) in giaPhim)
                {
                    var film = films.GetValueOrDefault(title) ?? new MovieSummary(title, "", "");
                    films[title] = film with { Title = title, BasePrice = price, Rooms = phongPhim[title], PosterUrl = posters.GetValueOrDefault(title, "") };
                }

                File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(films.Values, CinemaMessages.CatalogJson));
                MessageBox.Show(this, "Đã lưu danh sách phim JSON.");
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"Không thể ghi file: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"Không có quyền ghi file: {ex.Message}");
            }
        }

        private async void btnExportRevenue_Click(object sender, EventArgs e)
        {
            if (giaPhim.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu phim.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Xuất thống kê phòng vé";
                dialog.Filter = "Text files (*.txt)|*.txt";
                dialog.FileName = "output5.txt";
                dialog.DefaultExt = "txt";
                dialog.AddExtension = true;

                if (dialog.ShowDialog() != DialogResult.OK) return;

                List<string> phimDaSapXep = giaPhim.Keys.OrderByDescending(ten => doanhthuPhim.ContainsKey(ten) ? doanhthuPhim[ten] : 0m).ThenBy(ten => ten).ToList();

                pbExport.Minimum = 0;
                pbExport.Maximum = phimDaSapXep.Count;
                pbExport.Value = 0;

                this.Enabled = false;

                try
                {
                    using (StreamWriter writer = new StreamWriter(dialog.FileName, false, Encoding.UTF8))
                    {
                        await writer.WriteLineAsync("THỐNG KÊ PHÒNG VÉ");
                        await writer.WriteLineAsync();

                        int viTri = 0;
                        int hang = 0;
                        decimal? doanhthuTruoc = null;

                        foreach (string tenPhim in phimDaSapXep)
                        {
                            viTri++;

                            decimal doanhthu = doanhthuPhim.ContainsKey(tenPhim) ? doanhthuPhim[tenPhim] : 0m;

                            if (!doanhthuTruoc.HasValue || doanhthu != doanhthuTruoc.Value)
                            {
                                hang = viTri;
                            }

                            doanhthuTruoc = doanhthu;

                            int veBan = invoices.Values
                                .Where(order => order.Paid && order.Invoice.Title == tenPhim)
                                .Sum(order => order.Invoice.Seats.Length);
                            int tongVe = phongPhim[tenPhim].Length * CinemaMessages.SeatFactors.Count;
                            int veTon = tongVe - veBan;
                            double tiLe = tongVe > 0 ? (double)veBan / tongVe * 100 : 0;

                            string thongKe =
                                $"Tên phim: {tenPhim}{Environment.NewLine}" +
                                $"Số vé bán: {veBan}{Environment.NewLine}" +
                                $"Số vé tồn: {veTon}{Environment.NewLine}" +
                                $"Tỉ lệ bán: {tiLe:F2}%{Environment.NewLine}" +
                                $"Doanh thu: {doanhthu:N0} đ{Environment.NewLine}" +
                                $"Xếp hạng doanh thu: {hang}{Environment.NewLine}" +
                                "--------------------------------";

                            await writer.WriteLineAsync(thongKe);
                            await writer.FlushAsync();

                            pbExport.Value = viTri;
                            pbExport.Refresh();
                        }
                    }
                    MessageBox.Show("Đã xuất thống kê!");
                }
                catch (IOException ex)
                {
                    pbExport.Value = 0;
                    MessageBox.Show("Không thể ghi file: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    pbExport.Value = 0;
                    MessageBox.Show("Không có quyền ghi file: " + ex.Message);
                }
                finally
                {
                    this.Enabled = true;
                }
            }
        }

        private async void btnLoadCatalog_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string json = await File.ReadAllTextAsync(dialog.FileName);
                var movies = ReadFilmList(json);

                await ShowMovieCatalogAsync(movies);
            }
            catch (JsonException)
            {
                MessageBox.Show(this, "The file does not contain a valid movie catalog.");
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"Could not read the file: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"Could not read the file: {ex.Message}");
            }
            catch (WebView2RuntimeNotFoundException)
            {
                MessageBox.Show(this, "Install the Microsoft Edge WebView2 Runtime to display the posters.");
            }
        }

        private async void btnImportMoveek_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "movie-catalog.json"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
                return;

            // Hiện thanh tiến trình trước khi tải Moveek. Khối finally sẽ ẩn thanh và bật lại nút dù nhập thành công hay gặp lỗi.

            btnImportMoveek.Enabled = false;
            btnLoadCatalog.Enabled = false;
            btnBackToCatalog.Enabled = false;
            pbImportMoveek.Style = ProgressBarStyle.Marquee;
            pbImportMoveek.MarqueeAnimationSpeed = 30;
            pbImportMoveek.Visible = true;

            string message;

            try
            {
                List<MovieSummary> movies = await LoadMoveekMoviesAsync();

                if (movies.Count == 0)
                {
                    message = "No now-showing movies were found.";
                }
                else
                {
                    // Trang web trả về HTML. File JSON chỉ lưu thông tin phim đã trích ra để đọc lại khi cần.

                    string json = JsonSerializer.Serialize(
                        movies,
                        CinemaMessages.CatalogJson);

                    await File.WriteAllTextAsync(saveDialog.FileName, json);
                    await ShowMovieCatalogAsync(movies);

                    message = $"Saved {movies.Count} movies.";
                }
            }
            catch (HttpRequestException ex)
            {
                message = $"Could not fetch Moveek: {ex.Message}";
            }
            catch (TaskCanceledException)
            {
                message = "The Moveek request timed out.";
            }
            catch (IOException ex)
            {
                message = $"Could not save the catalog: {ex.Message}";
            }
            catch (UnauthorizedAccessException ex)
            {
                message = $"Could not save the catalog: {ex.Message}";
            }
            catch (WebView2RuntimeNotFoundException)
            {
                message = "The JSON was saved. Install the Microsoft Edge WebView2 Runtime to display the posters.";
            }
            finally
            {
                pbImportMoveek.MarqueeAnimationSpeed = 0;
                pbImportMoveek.Visible = false;
                btnImportMoveek.Enabled = true;
                btnLoadCatalog.Enabled = true;
                btnBackToCatalog.Enabled = currentCatalog.Count > 0;
            }

            MessageBox.Show(this, message);
        }
    }
}
