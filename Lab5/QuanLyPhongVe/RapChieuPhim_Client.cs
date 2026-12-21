using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Windows.Forms;
using System.Text.Json;

namespace Task_4
{
    public partial class RapChieuPhim : Form
    {
        // Dictionary for Film price, Film room and Seat Price
        Dictionary<string, decimal> giaPhim = new Dictionary<string, decimal>();
        Dictionary<string, int[]> phongPhim = new Dictionary<string, int[]>();
        private readonly Dictionary<(string Title, int Room), HashSet<string>> gheDaBan = new();
        private readonly Dictionary<Guid, TicketInvoice> unpaidInvoices = new();
        private readonly Dictionary<Guid, TicketPaymentForm> paymentForms = new();
        private readonly HashSet<Guid> confirmedInvoices = new();
        private readonly ToolTip seatPrices = new();
        private readonly Guid? staffTicket;
        private Guid? displayedInvoiceId;
        private SeatPickerForm? activeSeatPicker;

        /*
         Adding TCP into my Lab2 cinema UI with seperated admin (server side) and user (client side) forms
         */

        //Adding tcp related variable
        private TcpClient? _client;
        private CinemaConnection? serverConnection;
        private string? _pendingFilmTitle;
        // Main function
        public RapChieuPhim()
        {
            InitializeComponent();

            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (CheckBox seat in tlbGhe.Controls.OfType<CheckBox>())
                seat.CheckedChanged += (_, _) => RefreshSeatPrices();
            FormClosed += (_, _) => seatPrices.Dispose();
            CapNhatGhe();
        }

        /// <summary>Mở form để nhân viên đặt vé cho khách qua server trên cùng máy.</summary>
        /// <param name="port">Cổng TCP mà server đang mở.</param>
        /// <param name="filmTitle">Tên phim chọn sẵn. Nếu để trống thì nhân viên tự chọn.</param>
        /// <param name="staffTicket">Mã phiên để server tìm đúng client nhận hóa đơn.</param>
        /// <param name="recipientAddress">Địa chỉ client hiển thị cho nhân viên kiểm tra trước khi đặt.</param>
        internal RapChieuPhim(int port, string? filmTitle, Guid staffTicket, string recipientAddress) : this()
        {
            Text = "Rạp Chiếu Phim - Đặt vé cho khách";
            btnHelp.Visible = false;
            btnMuaVe.Left = btnHelp.Left;
            btnMuaVe.Width = txtEmail.Width;
            btnMuaVe.Text = "Đặt vé cho khách";
            _pendingFilmTitle = filmTitle;
            this.staffTicket = staffTicket;
            tlbGhe.Visible = false;
            lblStaffSeatCount.Visible = true;
            staffSeatCount.Visible = true;
            staffSeatCount.Maximum = CinemaMessages.SeatFactors.Count;
            btnOpenSeatPicker.Visible = true;
            lblStaffSeats.Visible = true;
            RefreshSeatPrices();
            lblBookingNotice.Text = $"Gửi hóa đơn tới client: {recipientAddress}";
            txtIp.Text = IPAddress.Loopback.ToString();
            txtPort.Text = port.ToString(CultureInfo.InvariantCulture);
            Shown += async (_, _) => await ConnectToServerAsync(txtIp.Text, port);
        }

        //Adding receiving information loop to gather sql data from server side

        private async Task ReceiveLoopAsync(StreamReader doc)
        {
            try
            {
                while (await doc.ReadLineAsync() is string line)
                {
                    int separator = line.IndexOf('|');
                    string command = separator < 0 ? line : line[..separator];
                    string payload = separator < 0 ? "" : line[(separator + 1)..];
                    switch (command)
                    {
                        case "XOA_PHIM":
                            giaPhim.Clear();
                            phongPhim.Clear();
                            gheDaBan.Clear();
                            cboPhim.Items.Clear();
                            cboPhong.Items.Clear();
                            CapNhatGhe();
                            break;
                        case "PHIM":
                            if (JsonSerializer.Deserialize<BookingFilm>(payload) is BookingFilm film)
                            {
                                giaPhim[film.Title] = film.BasePrice;
                                phongPhim[film.Title] = film.Rooms;
                                if (!cboPhim.Items.Contains(film.Title))
                                    cboPhim.Items.Add(film.Title);

                                if (_pendingFilmTitle == film.Title)
                                {
                                    cboPhim.SelectedItem = film.Title;
                                    _pendingFilmTitle = null;
                                }
                            }
                            break;
                        case "GHE_DA_BAN":
                        case "CAP_NHAT_GHE":
                            if (JsonSerializer.Deserialize<BookingNotice>(payload) is BookingNotice update)
                            {
                                var key = (update.Title, update.Room);
                                if (!gheDaBan.TryGetValue(key, out var occupied))
                                    gheDaBan[key] = occupied = new HashSet<string>();
                                occupied.UnionWith(update.Seats);
                                CapNhatGhe(resetSelection: false);

                                // Các client chỉ cần biết phim, phòng và ghế nào vừa được đặt. Tên khách và số tiền nằm trong hóa đơn gửi riêng.
                                if (command == "CAP_NHAT_GHE")
                                    lblBookingNotice.Text = $"Vừa đặt vé: {update.Title} | Phòng {update.Room} | Ghế {string.Join(", ", update.Seats)}";
                            }
                            break;
                        case "HO_TRO_OK":
                            lblBookingNotice.Text = "Đã gửi tên và email. Vui lòng chờ nhân viên hỗ trợ.";
                            break;
                        case "MUA_OK":
                        case "HOA_DON":
                            if (JsonSerializer.Deserialize<TicketInvoice>(payload) is TicketInvoice invoice)
                            {
                                string status = confirmedInvoices.Contains(invoice.Id)
                                    ? "Đã xác nhận thanh toán mô phỏng." : "Chờ thanh toán";
                                txtKetQua.Text = TicketPaymentForm.FormatReceipt(invoice) + "\r\n\r\n" + status;
                                displayedInvoiceId = invoice.Id;
                                if (command == "HOA_DON")
                                {
                                    unpaidInvoices[invoice.Id] = invoice;
                                    ShowPayment(invoice);
                                    if (serverConnection is { } connection)
                                        await connection.SendAsync(CinemaMessages.Encode("DA_NHAN_QR", invoice.Id));
                                }
                            }
                            break;
                        case "THANH_TOAN_OK":
                            Guid paidId = JsonSerializer.Deserialize<Guid>(payload);
                            bool firstConfirmation = confirmedInvoices.Add(paidId);
                            unpaidInvoices.Remove(paidId);
                            if (paymentForms.TryGetValue(paidId, out TicketPaymentForm? paidForm))
                                paidForm.MarkPaid();
                            if (firstConfirmation && displayedInvoiceId == paidId)
                                txtKetQua.AppendText("\r\nĐã xác nhận thanh toán mô phỏng.");
                            break;
                        case "THANH_TOAN_LOI":
                            if (JsonSerializer.Deserialize<PaymentError>(payload) is PaymentError error
                                && paymentForms.TryGetValue(error.InvoiceId, out TicketPaymentForm? failedForm))
                            {
                                failedForm.ShowError(error.Message);
                            }
                            break;
                        case "MUA_LOI":
                            MessageBox.Show(this, payload);
                            break;
                    }
                }
            }
            catch (JsonException)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Server gửi dữ liệu JSON không hợp lệ.");
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                _client?.Dispose();
                serverConnection = null;
                if (!IsDisposed && !Disposing)
                {
                    activeSeatPicker?.UpdateAvailability(false, null);
                    btnOpenSeatPicker.Enabled = false;
                    lblTrangThai.Text = "Status: Disconnected";
                    btnKetNoi.Enabled = true;
                    txtIp.Enabled = true;
                    txtPort.Enabled = true;
                    foreach (Guid invoiceId in unpaidInvoices.Keys)
                    {
                        if (paymentForms.TryGetValue(invoiceId, out TicketPaymentForm? form))
                            form.ShowError("Mất kết nối. Hóa đơn đã hết phiên.");
                    }
                    unpaidInvoices.Clear();
                }
            }
        }

        // invoice là hóa đơn của khách. Nếu cửa sổ đã mở thì đưa nó lên để xem tiếp.
        private void ShowPayment(TicketInvoice invoice)
        {
            if (paymentForms.TryGetValue(invoice.Id, out TicketPaymentForm? existing))
            {
                existing.Activate();
                return;
            }

            var payment = new TicketPaymentForm(invoice, ConfirmPaymentAsync);
            paymentForms.Add(invoice.Id, payment);
            payment.FormClosed += (_, _) => paymentForms.Remove(invoice.Id);
            payment.Show(this);
        }

        private async void btnHelp_Click(object sender, EventArgs e)
        {
            var help = new BookingHelp(txtHoTen.Text.Trim(), txtEmail.Text.Trim());
            if (help.Customer.Length == 0 || !TicketEmail.ValidAddress(help.Email))
            {
                MessageBox.Show(this, "Vui lòng nhập họ tên và email hợp lệ.");
                return;
            }

            if (serverConnection is null || !await serverConnection.SendAsync(CinemaMessages.Encode("HO_TRO", help)))
                MessageBox.Show(this, "Vui lòng kết nối tới server trước.");
        }

        // Gửi mã hóa đơn khi khách bấm xác nhận. Trạng thái đã thanh toán chỉ hiện sau khi server trả lời.
        private Task<bool> ConfirmPaymentAsync(Guid invoiceId) =>
            serverConnection?.SendAsync(CinemaMessages.Encode("XAC_NHAN_THANH_TOAN", invoiceId))
            ?? Task.FromResult(false);

        // resetSelection xóa lựa chọn cũ khi đổi phim hoặc phòng. Khi người khác đặt vé, chỉ bỏ chọn ghế vừa bị giữ.
        private void CapNhatGhe(bool resetSelection = true)
        {
            var seats = tlbGhe.Controls.OfType<CheckBox>();
            bool roomSelected = cboPhong.SelectedItem is int;
            int room = (cboPhong.SelectedItem as int?) ?? 0;
            string? title = cboPhim.SelectedItem as string;
            var occupied = title is null ? null : gheDaBan.GetValueOrDefault((title, room));

            foreach (CheckBox seat in seats)
            {
                bool available = title is not null && roomSelected && occupied?.Contains(seat.Name) != true;
                if (resetSelection || !available)
                    seat.Checked = false;
                seat.Enabled = available;
            }

            btnOpenSeatPicker.Enabled = title is not null && roomSelected;
            if (activeSeatPicker is SeatPickerForm picker)
                picker.UpdateAvailability(title == picker.FilmTitle && room == picker.Room, occupied);

            RefreshSeatPrices();
        }

        // Tính lại tiền tạm tính từ giá phim và hệ số của từng ghế đang chọn.
        private void RefreshSeatPrices()
        {
            var seats = tlbGhe.Controls.OfType<CheckBox>();
            if (staffTicket.HasValue)
            {
                string[] selected = seats.Where(seat => seat.Checked)
                    .Select(seat => seat.Name).Order().ToArray();
                lblStaffSeats.Text = selected.Length == 0
                    ? "Chưa chọn ghế."
                    : $"{selected.Length}/{staffSeatCount.Value} ghế: {string.Join(", ", selected)}";
            }

            if (cboPhim.SelectedItem is not string title || !giaPhim.TryGetValue(title, out decimal basePrice))
            {
                label5.Text = "Chọn ghế";
                return;
            }

            decimal total = 0m;
            foreach (CheckBox seat in seats)
            {
                decimal factor = CinemaMessages.SeatFactors[seat.Name];
                decimal price = CinemaMessages.PriceForSeat(basePrice, seat.Name);
                seatPrices.SetToolTip(seat, $"{seat.Name} ×{factor:0.##}: {price:N0} đ");
                if (seat.Checked)
                    total += price;
            }
            label5.Text = total > 0 ? $"Ghế • Tạm tính {total:N0} đ" : "Chọn ghế";
        }

        private void staffSeatCount_ValueChanged(object sender, EventArgs e)
        {
            int count = (int)staffSeatCount.Value;
            foreach (CheckBox seat in tlbGhe.Controls.OfType<CheckBox>()
                         .Where(seat => seat.Checked).OrderBy(seat => seat.Name).Skip(count).ToArray())
                seat.Checked = false;
            RefreshSeatPrices();
        }

        // Mở sơ đồ ghế theo phim, phòng và số vé đang chọn. Chỉ áp dụng lựa chọn khi nhân viên xác nhận.
        private void btnOpenSeatPicker_Click(object sender, EventArgs e)
        {
            if (serverConnection is null)
            {
                MessageBox.Show(this, "Hãy kết nối tới server để xem ghế hiện có.");
                return;
            }

            if (cboPhim.SelectedItem is not string title || cboPhong.SelectedItem is not int room
                || !giaPhim.TryGetValue(title, out decimal price))
                return;

            var seats = tlbGhe.Controls.OfType<CheckBox>().ToArray();
            using var picker = new SeatPickerForm(title, room, price, (int)staffSeatCount.Value,
                seats.Where(seat => seat.Checked).Select(seat => seat.Name));
            picker.UpdateAvailability(true, gheDaBan.GetValueOrDefault((title, room)));

            activeSeatPicker = picker;
            try
            {
                if (picker.ShowDialog(this) != DialogResult.OK)
                    return;

                var selected = picker.SelectedSeats.ToHashSet();
                foreach (CheckBox seat in seats)
                    seat.Checked = seat.Enabled && selected.Contains(seat.Name);
            }
            finally
            {
                activeSeatPicker = null;
            }
        }

        // Check box film Functions
        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboPhong.Items.Clear();
            CapNhatGhe();
            if (cboPhim.SelectedItem is not string title)
            {
                return;
            }

            if (phongPhim.TryGetValue(title, out var rooms))
            {
                foreach (int phong in rooms)
                {
                    cboPhong.Items.Add(phong);
                }
            }
        }

        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatGhe();
        }

        // Confirming to buy tickets
        private async void btnMuaVe_Click(object sender, EventArgs e)
        {
            if (staffTicket == null && unpaidInvoices.Count > 0)
            {
                var invoice = unpaidInvoices.Values.LastOrDefault(ticket => !paymentForms.ContainsKey(ticket.Id))
                              ?? unpaidInvoices.Values.Last();
                ShowPayment(invoice);
                return;
            }

            string customer = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(customer))
            {
                MessageBox.Show(this, "Vui lòng nhập tên khách hàng.");
                return;
            }

            if (cboPhim.SelectedItem is not string title || cboPhong.SelectedItem is not int room)
            {
                MessageBox.Show(this, "Vui lòng chọn phim và phòng chiếu.");
                return;
            }

            string[] seats = tlbGhe.Controls.OfType<CheckBox>()
                .Where(seat => seat.Checked && seat.Enabled)
                .Select(seat => seat.Name)
                .ToArray();
            if (staffTicket.HasValue && seats.Length != (int)staffSeatCount.Value)
            {
                MessageBox.Show(this, $"Hãy chọn đủ {staffSeatCount.Value} ghế trước khi đặt vé.");
                return;
            }

            if (seats.Length == 0)
            {
                MessageBox.Show(this, "Vui lòng chọn ít nhất một ghế.");
                return;
            }

            string email = txtEmail.Text.Trim();
            if (!TicketEmail.ValidAddress(email))
            {
                MessageBox.Show(this, "Vui lòng nhập một địa chỉ email hợp lệ để nhận vé.");
                txtEmail.Focus();
                return;
            }

            var request = new BookingRequest(customer, title, room, seats, staffTicket, email);
            if (serverConnection is null || !await serverConnection.SendAsync(CinemaMessages.Encode("MUA_VE", request)))
                MessageBox.Show(this, "Vui lòng kết nối tới server trước.");
        }

        //Disconnected to the server and end receiving when closing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _client?.Dispose();
            base.OnFormClosing(e);
        }

        private async void btnKetNoi_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port <1 || port > 65535) //Check whether port is in the range of ports in a computer
            {
                MessageBox.Show("Port phải từ 1 đến 65535.");
                return;
            }

            await ConnectToServerAsync(txtIp.Text.Trim(), port);
        }

        private async Task ConnectToServerAsync(string host, int port)
        {
            btnKetNoi.Enabled = false;
            if (staffTicket is null)
                lblBookingNotice.Text = "";

            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);

                NetworkStream luong = _client.GetStream();
                var writer = new StreamWriter(luong, Encoding.UTF8) { AutoFlush = true };
                serverConnection = new CinemaConnection(writer, host);
                lblTrangThai.Text = $"Status: Connected\n{_client.Client.LocalEndPoint}";
                _ = ReceiveLoopAsync(new StreamReader(luong, Encoding.UTF8));
                txtIp.Enabled = false;
                txtPort.Enabled = false;
            }
            catch (SocketException)
            {
                _client?.Dispose();
                if (IsDisposed || Disposing)
                    return;

                lblTrangThai.Text = "Status: Connect failed";
                MessageBox.Show("Không kết nối được tới Server");
                btnKetNoi.Enabled = true;
            }
            catch (ObjectDisposedException) when (IsDisposed || Disposing)
            {
            }
        }
    }
}
