namespace Task_4;

internal sealed class SeatPickerForm : Form
{
    private readonly Dictionary<string, CheckBox> seats = new();
    private readonly decimal basePrice;
    private readonly int ticketCount;
    private readonly Button confirm = new() { Text = "Dùng ghế đã chọn" };
    private readonly Label summary = new();
    private IReadOnlySet<string>? occupiedSeats;
    private bool roomAvailable;

    internal string FilmTitle { get; }
    internal int Room { get; }
    internal string[] SelectedSeats => seats.Values.Where(seat => seat.Checked)
        .Select(seat => seat.Name).ToArray();

    /// <summary>Hiện sơ đồ ghế để nhân viên chọn đủ số vé cho phim và phòng đang đặt.</summary>
    /// <param name="filmTitle">Tên phim đang đặt vé.</param>
    /// <param name="room">Phòng chiếu dùng để lấy trạng thái ghế.</param>
    /// <param name="price">Giá vé gốc trước khi nhân hệ số ghế.</param>
    /// <param name="count">Số ghế nhân viên cần chọn.</param>
    /// <param name="selected">Các mã ghế đã chọn ở lần mở trước, nếu có.</param>
    internal SeatPickerForm(string filmTitle, int room, decimal price, int count, IEnumerable<string> selected)
    {
        FilmTitle = filmTitle;
        Room = room;
        basePrice = price;
        ticketCount = count;
        Text = $"Chọn ghế • Phòng {room}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(600, 358);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var film = new Label { Bounds = new Rectangle(16, 12, 568, 26), Text = filmTitle, AutoEllipsis = true };
        var screen = new Label
        {
            Bounds = new Rectangle(16, 44, 568, 32),
            Text = "MÀN HÌNH",
            BackColor = SystemColors.ControlLight,
            TextAlign = ContentAlignment.MiddleCenter
        };
        var grid = new TableLayoutPanel
        {
            Bounds = new Rectangle(16, 86, 568, 190),
            ColumnCount = 5,
            RowCount = 3
        };

        for (int column = 0; column < grid.ColumnCount; column++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        for (int row = 0; row < grid.RowCount; row++)
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / grid.RowCount));

        var selectedSeats = selected.ToHashSet();
        foreach (string code in CinemaMessages.SeatFactors.Keys.Order())
        {
            var seat = new CheckBox
            {
                Name = code,
                Checked = selectedSeats.Contains(code),
                Appearance = Appearance.Button,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            seat.CheckedChanged += (_, _) => RefreshSelection();
            seats.Add(code, seat);
            grid.Controls.Add(seat);
        }

        summary.Bounds = new Rectangle(16, 284, 568, 25);
        confirm.Bounds = new Rectangle(303, 317, 178, 31);
        confirm.DialogResult = DialogResult.OK;
        var cancel = new Button
        {
            Text = "Hủy",
            Bounds = new Rectangle(489, 317, 95, 31),
            DialogResult = DialogResult.Cancel
        };
        AcceptButton = confirm;
        CancelButton = cancel;
        Controls.AddRange([film, screen, grid, summary, confirm, cancel]);
        RefreshSelection();
    }

    // available cho biết phòng còn dùng được không. occupied chứa mã các ghế đang được giữ trong phòng.
    internal void UpdateAvailability(bool available, IReadOnlySet<string>? occupied)
    {
        roomAvailable = available;
        occupiedSeats = occupied;

        // Nếu ghế đang chọn vừa bị giữ ở client khác thì bỏ chọn ghế đó để nhân viên chọn lại.
        foreach (CheckBox seat in seats.Values)
        {
            if (!roomAvailable || occupiedSeats?.Contains(seat.Name) == true)
                seat.Checked = false;
        }

        RefreshSelection();
    }

    // Cập nhật số ghế và tiền tạm tính. Nút xác nhận chỉ bật khi đã chọn đúng số vé.
    private void RefreshSelection()
    {
        string[] selected = SelectedSeats;
        foreach (CheckBox seat in seats.Values)
        {
            bool occupied = occupiedSeats?.Contains(seat.Name) == true;
            seat.Text = occupied
                ? $"{seat.Name}\nĐã đặt"
                : $"{seat.Name}\n{CinemaMessages.PriceForSeat(basePrice, seat.Name):N0} đ";
            seat.Enabled = roomAvailable && !occupied && (seat.Checked || selected.Length < ticketCount);
        }

        decimal total = selected.Sum(code => CinemaMessages.PriceForSeat(basePrice, code));
        summary.Text = roomAvailable
            ? $"Đã chọn {selected.Length}/{ticketCount} ghế  •  Tạm tính {total:N0} đ"
            : "Phòng chiếu không còn khả dụng. Hãy đóng cửa sổ và chọn lại.";
        confirm.Enabled = roomAvailable && selected.Length == ticketCount;
    }
}
