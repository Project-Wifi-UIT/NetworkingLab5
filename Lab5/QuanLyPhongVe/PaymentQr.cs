using QRCoder;

namespace Task_4;

internal static class PaymentQr
{
    internal static byte[] CreatePng(TicketInvoice invoice)
    {
        string payload = FormattableString.Invariant($"OEC DEMO | Invoice {invoice.Id:N} | {invoice.Total:0} VND");
        using var data = QRCodeGenerator.GenerateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        using var qr = new PngByteQRCode(data);
        return qr.GetGraphic(8);
    }

    internal static Bitmap Create(TicketInvoice invoice)
    {
        using var stream = new MemoryStream(CreatePng(invoice));
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
