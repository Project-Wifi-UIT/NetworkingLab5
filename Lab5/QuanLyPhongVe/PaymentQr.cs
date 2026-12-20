using QRCoder;

namespace Task_4;

internal static class PaymentQr
{
    internal static Bitmap Create(TicketInvoice invoice)
    {
        string payload = FormattableString.Invariant($"OEC DEMO | Invoice {invoice.Id:N} | {invoice.Total:0} VND");
        using var data = QRCodeGenerator.GenerateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        using var qr = new PngByteQRCode(data);
        using var stream = new MemoryStream(qr.GetGraphic(8));
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
