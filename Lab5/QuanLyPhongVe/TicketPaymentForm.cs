namespace Task_4;

internal sealed class TicketPaymentForm : Form
{
    private readonly Button confirmButton;
    private readonly Label status;
    private readonly PictureBox qr;
    private bool paid;

    /// <summary>Hiện hóa đơn từng ghế và nút xác nhận thanh toán mô phỏng cho khách.</summary>
    /// <param name="invoice">Hóa đơn từ server, gồm mã hóa đơn, thông tin vé và giá từng ghế.</param>
    /// <param name="confirm">Hàm gửi mã hóa đơn khi khách bấm xác nhận. Kết quả cho biết đã gửi được yêu cầu.</param>
    internal TicketPaymentForm(TicketInvoice invoice, Func<Guid, Task<bool>> confirm)
    {
        Text = "Thanh toán vé";
        ClientSize = new Size(505, 395);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var receipt = new TextBox
        {
            Bounds = new Rectangle(12, 12, 292, 325),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Text = FormatReceipt(invoice)
        };
        qr = new PictureBox
        {
            Bounds = new Rectangle(310, 26, 185, 185),
            BorderStyle = BorderStyle.FixedSingle,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = PaymentQr.Create(invoice),
            AccessibleName = "Mã QR mô phỏng"
        };
        var qrTitle = new Label
        {
            Bounds = new Rectangle(324, 219, 168, 44),
            Text = "QR mô phỏng\nKhông chuyển tiền",
            TextAlign = ContentAlignment.TopCenter
        };
        status = new Label
        {
            Bounds = new Rectangle(12, 353, 249, 35),
            Text = "Chờ xác nhận thanh toán"
        };
        confirmButton = new Button
        {
            Bounds = new Rectangle(270, 348, 223, 34),
            Text = "Xác nhận thanh toán mô phỏng"
        };
        confirmButton.Click += async (_, _) =>
        {
            if (paid)
            {
                Close();
                return;
            }

            confirmButton.Enabled = false;
            status.Text = "Đang chờ server xác nhận…";
            if (!await confirm(invoice.Id) && !IsDisposed)
                ShowError("Mất kết nối tới server.");
        };
        Controls.AddRange([receipt, qr, qrTitle, status, confirmButton]);
    }

    // Định dạng hóa đơn dùng chung cho cửa sổ nhân viên và cửa sổ của khách.
    internal static string FormatReceipt(TicketInvoice invoice)
    {
        var seats = invoice.Seats.Select(seat => $"{seat.Seat} (×{seat.Factor:0.##})  {seat.Price:N0} đ");
        return $"Khách: {invoice.Customer}\r\nPhim: {invoice.Title}\r\nPhòng: {invoice.Room}\r\n"
            + $"Mã hóa đơn: {invoice.Id:N}\r\n\r\n{string.Join("\r\n", seats)}\r\n\r\n"
            + $"Tổng: {invoice.Total:N0} đ";
    }

    // Cập nhật cửa sổ sau khi server xác nhận thành công và cho khách đóng hóa đơn.
    internal void MarkPaid()
    {
        paid = true;
        status.Text = "Server đã xác nhận thanh toán.";
        confirmButton.Text = "Đóng";
        confirmButton.Enabled = true;
    }

    internal void ShowError(string message)
    {
        status.Text = message;
        confirmButton.Enabled = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            qr?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
