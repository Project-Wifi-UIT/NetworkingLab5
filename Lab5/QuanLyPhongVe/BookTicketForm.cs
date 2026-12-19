namespace Task_4;

public partial class RapChieuPhim_Server
{
    private BookTicketForm? desk;
    private readonly Dictionary<CinemaConnection, BookingHelp> helpRequests = new();

    private void RemoveHelp(CinemaConnection client)
    {
        if (helpRequests.Remove(client))
            desk?.RemoveHelp(client);
    }

    private void OpenBookingDesk(object? sender, EventArgs e)
    {
        if (desk == null)
        {
            desk = new BookTicketForm(this);
            desk.FormClosed += (_, _) => desk = null;
            desk.Show(this);
        }
        desk.WindowState = FormWindowState.Normal;
        desk.Activate();
    }

    private sealed class BookTicketForm : Form
    {
        private readonly RapChieuPhim_Server server;
        private readonly ComboBox clients = Choice(), films = Choice(), rooms = Choice();
        private readonly TextBox customer = new(), email = new();
        private readonly NumericUpDown count = new() { Minimum = 1, Maximum = CinemaMessages.SeatFactors.Count };
        private readonly Button pick = new() { Text = "Chọn ghế" };
        private readonly Button submit = new() { Text = "Xác nhận đặt vé" };
        private readonly Label summary = new(), state = new(), details = new(), hint = new();
        private readonly PictureBox qr = new() { SizeMode = PictureBoxSizeMode.Zoom };
        private readonly ListView log = new()
        {
            View = View.Details, FullRowSelect = true, MultiSelect = false,
            HideSelection = false, BorderStyle = BorderStyle.None, GridLines = false
        };
        private string[] seats = [];
        private bool sending;
        private static ComboBox Choice() => new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private static readonly Color Ink = Color.FromArgb(19, 37, 72);
        private static readonly Color Teal = Color.FromArgb(0, 111, 105);

        internal BookTicketForm(RapChieuPhim_Server owner)
        {
            server = owner;
            Text = "Book ticket";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96, 96);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(239, 243, 249);
            ForeColor = Ink;
            ClientSize = new Size(1000, 615);

            var entry = Card(18, 16, 564, 350);
            var payment = Card(596, 16, 386, 350);
            var history = Card(18, 380, 964, 219);
            Heading(entry, "Đặt vé cho khách", 16);
            Field(entry, "Client nhận hóa đơn", clients, 18, 53, 252);
            Field(entry, "Họ và tên", customer, 286, 53, 260);
            Field(entry, "Email nhận vé", email, 18, 115, 252);
            Field(entry, "Phim", films, 286, 115, 260);
            Field(entry, "Phòng", rooms, 18, 177, 118);
            Field(entry, "Số vé", count, 150, 177, 120);
            Place(entry, pick, 286, 195, 260, 35);
            Place(entry, summary, 18, 241, 528, 45);
            Place(entry, submit, 18, 291, 528, 41);
            submit.FlatStyle = FlatStyle.Flat;
            submit.FlatAppearance.BorderSize = 0;
            submit.BackColor = Color.FromArgb(0, 96, 91);
            submit.ForeColor = Color.White;
            Heading(payment, "Thanh toán", 16);
            Place(payment, state, 16, 52, 354, 26);
            Place(payment, qr, 95, 78, 196, 196);
            Place(payment, details, 16, 275, 354, 68);
            state.TextAlign = details.TextAlign = ContentAlignment.TopCenter;
            state.Text = "Chọn hóa đơn trong nhật ký";
            details.Text = "QR mô phỏng • Không chuyển tiền";
            Heading(history, "Nhật ký đặt vé", 10);
            Place(history, hint, 235, 15, 710, 24);
            hint.TextAlign = ContentAlignment.TopRight;
            Place(history, log, 16, 49, 932, 156);
            foreach (var (title, width) in new[] { ("Trạng thái", 130), ("Khách", 125), ("Email", 176),
                ("Phim", 145), ("Phòng", 78), ("Ghế", 82), ("Tổng (đ)", 90), ("Client", 135) })
                log.Columns.Add(title, width);

            clients.Format += (_, e) => e.Value = ((CinemaConnection)e.ListItem!).Address;
            clients.FormattingEnabled = true;
            clients.SelectedIndexChanged += (_, _) => UpdateSummary();
            films.SelectedIndexChanged += (_, _) => LoadRooms();
            rooms.SelectedIndexChanged += (_, _) => ClearSeats();
            count.ValueChanged += (_, _) => ClearSeats();
            pick.Click += (_, _) => ChooseSeats();
            submit.Click += async (_, _) => await SubmitAsync();
            log.ItemActivate += (_, _) => LoadHelp();
            log.SelectedIndexChanged += (_, _) => DisplayPayment();
            RefreshChoices();
            if (owner.cboCatalogFilm.SelectedItem is MovieSummary movie && films.Items.Contains(movie.Title))
                films.SelectedItem = movie.Title;
            Shown += (_, _) =>
            {
                foreach (var order in server.invoices.Values)
                    ShowOrder(order);
                foreach (var (client, help) in server.helpRequests)
                    ShowHelp(client, help);
            };
        }

        private Panel Card(int x, int y, int width, int height)
        {
            var panel = new Panel { BackColor = Color.White };
            Place(this, panel, x, y, width, height);
            return panel;
        }

        private static void Place(Control parent, Control child, int x, int y, int w, int h)
        {
            child.Bounds = new Rectangle(x, y, w, h);
            parent.Controls.Add(child);
        }

        private void Heading(Control parent, string text, int y) =>
            Place(parent, new Label { Text = text, Font = new Font(Font.FontFamily, 14, FontStyle.Bold) }, 16, y, 310, 32);

        private static void Field(Control parent, string text, Control input, int x, int y, int width)
        {
            Place(parent, new Label { Text = text }, x, y, width, 21);
            input.AccessibleName = text;
            Place(parent, input, x, y + 22, width, 29);
        }

        internal void RefreshChoices()
        {
            var previous = clients.SelectedItem;
            clients.Items.Clear();
            clients.Items.AddRange(server._ds.Values.Cast<object>().ToArray());
            if (previous != null && clients.Items.Contains(previous)) clients.SelectedItem = previous;
            else if (previous == null && clients.Items.Count == 1) clients.SelectedIndex = 0;

            string? title = films.SelectedItem as string;
            if (!films.Items.Cast<string>().SequenceEqual(server.giaPhim.Keys))
            {
                films.Items.Clear();
                films.Items.AddRange(server.giaPhim.Keys.ToArray());
                if (title != null && films.Items.Contains(title)) films.SelectedItem = title;
                else if (films.Items.Count > 0) films.SelectedIndex = 0;
            }
            else if (title != null && !rooms.Items.Cast<int>().SequenceEqual(server.phongPhim[title]))
                LoadRooms();
            UpdateSummary();
        }

        private void LoadRooms()
        {
            rooms.Items.Clear();
            if (films.SelectedItem is string title)
            {
                rooms.Items.AddRange(server.phongPhim[title].Cast<object>().ToArray());
                if (rooms.Items.Count > 0) rooms.SelectedIndex = 0;
            }
            ClearSeats();
        }

        private void ClearSeats()
        {
            seats = [];
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            pick.Enabled = rooms.SelectedItem != null;
            submit.Enabled = !sending && clients.SelectedItem != null && seats.Length == count.Value;
            summary.Text = clients.SelectedItem == null ? "Hãy kết nối và chọn client nhận hóa đơn."
                : films.SelectedItem is not string title ? "Hãy lưu giá và phòng trên server."
                : seats.Length == 0 ? "Chọn ghế để xem tổng tiền."
                : $"Ghế {string.Join(", ", seats)}   •   {seats.Sum(s => CinemaMessages.PriceForSeat(server.giaPhim[title], s)):N0} đ";
        }

        private void ChooseSeats()
        {
            if (films.SelectedItem is not string title || rooms.SelectedItem is not int room) return;
            using var picker = new SeatPickerForm(title, room, server.giaPhim[title], (int)count.Value, seats);
            picker.UpdateAvailability(true, server.reservedSeats.GetValueOrDefault((title, room)));
            if (picker.ShowDialog(this) == DialogResult.OK)
            {
                seats = picker.SelectedSeats;
                UpdateSummary();
            }
        }

        private async Task SubmitAsync()
        {
            if (sending || clients.SelectedItem is not CinemaConnection recipient ||
                films.SelectedItem is not string title || rooms.SelectedItem is not int room) return;
            var request = new BookingRequest(customer.Text.Trim(), title, room, seats, null, email.Text.Trim());
            if (request.Customer.Length == 0 || !TicketEmail.ValidAddress(request.Email))
            {
                MessageBox.Show(this, "Nhập họ tên và một địa chỉ email hợp lệ.");
                return;
            }
            decimal total = seats.Sum(s => CinemaMessages.PriceForSeat(server.giaPhim[title], s));
            string review = $"{request.Customer} • {request.Email}\n{title} • Phòng {room}\nGhế {string.Join(", ", seats)} • {total:N0} đ\nGửi hóa đơn tới {recipient.Address}?";
            if (MessageBox.Show(this, review, "Xác nhận đặt vé", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (!server._ds.Values.Contains(recipient) || !server.giaPhim.TryGetValue(title, out var price)
                || total != request.Seats.Sum(s => CinemaMessages.PriceForSeat(price, s)))
            {
                MessageBox.Show(this, "Kết nối hoặc giá vé đã thay đổi. Hãy kiểm tra lại.");
                return;
            }
            sending = true;
            submit.Enabled = false;
            submit.Parent!.Enabled = false;
            try
            {
                var result = await server.BookTicketsAsync(request, recipient);
                if (IsDisposed) return;
                if (result.Error != null) MessageBox.Show(this, result.Error);
                else
                {
                    customer.Clear();
                    email.Clear();
                    ClearSeats();
                }
            }
            finally
            {
                sending = false;
                if (!IsDisposed)
                {
                    submit.Parent!.Enabled = true;
                    UpdateSummary();
                }
            }
        }

        internal void ShowHelp(CinemaConnection client, BookingHelp help)
        {
            RemoveHelp(client);
            var row = new ListViewItem(new[] { "Cần hỗ trợ", help.Customer, help.Email, "", "", "", "", client.Address })
                { Tag = client, ForeColor = Color.DarkOrange };
            log.Items.Insert(0, row);
            row.Selected = true;
            row.EnsureVisible();
            UpdateHint();
        }

        internal void RemoveHelp(CinemaConnection client)
        {
            log.Items.Cast<ListViewItem>().FirstOrDefault(row => ReferenceEquals(row.Tag, client))?.Remove();
            UpdateHint();
        }

        private void UpdateHint() => hint.Text = server.helpRequests.Count > 0
            ? $"{server.helpRequests.Count} yêu cầu hỗ trợ • Nhấp đúp để điền thông tin"
            : $"{log.Items.Count} hóa đơn • Chọn một dòng để xem thanh toán";

        private void LoadHelp()
        {
            if (sending || log.SelectedItems.Count == 0 || log.SelectedItems[0].Tag is not CinemaConnection client
                || !server.helpRequests.TryGetValue(client, out var help)) return;
            clients.SelectedItem = client;
            customer.Text = help.Customer;
            email.Text = help.Email;
            ClearSeats();
        }

        internal void ShowOrder(PendingInvoice order, bool cancelled = false)
        {
            var bill = order.Invoice;
            string key = bill.Id.ToString("N");
            string status = cancelled ? "Đã hủy" : order.Paid ? "Đã thanh toán" : "Chờ thanh toán";
            var row = log.Items[key];
            bool added = row == null;
            if (row == null)
            {
                row = new ListViewItem(new[] { status, bill.Customer, order.Email, bill.Title, bill.Room.ToString(),
                    string.Join(", ", bill.Seats.Select(s => s.Seat)), bill.Total.ToString("N0"), order.Recipient.Address })
                    { Name = key };
                log.Items.Insert(0, row);
            }
            row.Text = status;
            row.ForeColor = cancelled ? Color.Firebrick : order.Paid ? Teal : Ink;
            row.Tag = cancelled ? null : order;
            UpdateHint();
            if (added)
            {
                row.Selected = true;
                row.EnsureVisible();
            }
            if (row.Selected) DisplayPayment();
        }

        private void DisplayPayment()
        {
            qr.Image?.Dispose();
            qr.Image = null;
            if (log.SelectedItems.Count == 0)
            {
                state.Text = "Chọn hóa đơn trong nhật ký";
                details.Text = "";
                return;
            }
            var row = log.SelectedItems[0];
            state.Text = row.Text;
            if (row.Tag is CinemaConnection)
            {
                details.Text = "Nhấp đúp vào yêu cầu để điền thông tin khách hàng.";
                return;
            }
            details.Text = "Đã trả ghế";
            if (row.Tag is not PendingInvoice order) return;
            var bill = order.Invoice;
            state.Text += $"   •   {bill.Total:N0} đ";
            if (!order.Paid) qr.Image = PaymentQr.Create(bill);
            details.Text = $"{bill.Customer} • Phòng {bill.Room} • {row.SubItems[5].Text}\n" +
                (order.Paid ? "Đã xác nhận trên client" : "QR mô phỏng • Xác nhận trên client") + $"\n{bill.Id:N}";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) qr?.Image?.Dispose();
            base.Dispose(disposing);
        }
    }
}
