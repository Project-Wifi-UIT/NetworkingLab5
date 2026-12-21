using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task_4;

internal enum TicketMailKind { Qr, Receipt }

internal sealed class GmailAccount(string address, string password)
{
    internal string Address { get; } = address;
    internal string Password { get; } = password;
}

internal static class TicketEmail
{
    internal static bool ValidAddress(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 254 &&
        !value.Any(char.IsControl) && MailboxAddress.TryParse(value, out var mailbox) &&
        mailbox.Address == value && value.Contains('@');

    internal static bool ValidPoster(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
        && uri.UserInfo.Length == 0;

    internal static async Task<string> SendAsync(TicketInvoice invoice, string email, string poster,
        TicketMailKind kind, GmailAccount? account)
    {
        string? host = account == null ? Environment.GetEnvironmentVariable("CINEMA_SMTP_HOST") : "smtp.gmail.com";
        bool preview = string.IsNullOrWhiteSpace(host);
        string from = preview ? "cinema@example.invalid" : account?.Address ?? Required("CINEMA_SMTP_USER");
        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress("OEC Movie Theatre", from));
        message.To.Add(MailboxAddress.Parse(email));

        bool paid = kind == TicketMailKind.Receipt;
        string heading = paid ? "Biên lai thanh toán thành công" : "Mã QR thanh toán vé";
        string note = paid ? "Đã thanh toán mô phỏng. Chúc bạn xem phim vui vẻ!"
            : "Vé đang chờ thanh toán. QR chỉ dùng để mô phỏng. Hãy xác nhận trên ứng dụng Client khi còn kết nối.";
        message.Subject = $"OEC Movie Theatre | {heading} | {invoice.Id:N}";
        string receipt = TicketPaymentForm.FormatReceipt(invoice);
        string url = WebUtility.HtmlEncode(poster);
        var body = new BodyBuilder { TextBody = $"{heading}\n{note}\n\n{receipt}\nPoster: {poster}" };
        string qrHtml = "";
        if (!paid)
        {
            var qr = body.LinkedResources.Add("payment-qr.png", PaymentQr.CreatePng(invoice),
                new ContentType("image", "png"));
            qr.ContentId = $"qr-{invoice.Id:N}@cinema.invalid";
            qrHtml = $"<img width=\"246\" src=\"cid:{qr.ContentId}\" alt=\"QR thanh toán mô phỏng\">";
        }

        body.HtmlBody = $"""
            <div style="max-width:520px;margin:auto;font:16px Arial;color:#162347">
              <p>OEC Movie Theatre</p>
              <h2>{heading}</h2>
              <p>{note}</p>
              {qrHtml}
              <p>{WebUtility.HtmlEncode(receipt).Replace("\r\n", "<br>")}</p>
              <a href="{url}"><img width="240" src="{url}" alt="Xem poster phim"></a>
            </div>
            """;
        message.Body = body.ToMessageBody();

        if (preview)
        {
            string folder = Path.Combine(Path.GetDirectoryName(FilmDatabase.DefaultPath)!, "Preview");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, $"{invoice.Id:N}-{(paid ? "receipt" : "qr")}.eml");
            await message.WriteToAsync(path);
            return $"Chưa cấu hình SMTP. Chỉ lưu bản xem trước tại {path}";
        }

        int port = account != null ? 587 : int.Parse(Environment.GetEnvironmentVariable("CINEMA_SMTP_PORT") ?? "587");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var smtp = new SmtpClient();
        await LoginAsync(smtp, host!, port, from, account?.Password ?? Required("CINEMA_SMTP_PASSWORD"), timeout.Token);
        await smtp.SendAsync(message, timeout.Token);
        return "Máy chủ SMTP đã nhận thư.";
    }

    internal static async Task VerifyAsync(GmailAccount account, CancellationToken cancellation)
    {
        using var smtp = new SmtpClient();
        await LoginAsync(smtp, "smtp.gmail.com", 587, account.Address, account.Password, cancellation);
    }

    private static async Task LoginAsync(SmtpClient smtp, string host, int port, string user, string password,
        CancellationToken cancellation)
    {
        await smtp.ConnectAsync(host, port, port == 465 ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls, cancellation);
        await smtp.AuthenticateAsync(user, password, cancellation);
    }

    internal static string Explain(Exception error) => error switch
    {
        MailKit.Security.AuthenticationException => "Đăng nhập thất bại. Kiểm tra địa chỉ Gmail và mật khẩu ứng dụng Google.",
        MailKit.Security.SslHandshakeException => "Lỗi TLS. Kiểm tra giờ hệ thống và chứng chỉ mạng.",
        OperationCanceledException => "Hết thời gian kết nối. Kiểm tra mạng và thử lại.",
        System.Net.Sockets.SocketException => "Không kết nối được máy chủ SMTP. Kiểm tra mạng và cổng SMTP.",
        SmtpCommandException ex => $"Máy chủ SMTP từ chối yêu cầu (mã {(int)ex.StatusCode}).",
        _ => $"Lỗi {error.GetType().Name}. Kiểm tra cấu hình gửi thư."
    };

    private static string Required(string key) =>
        Environment.GetEnvironmentVariable(key) ?? throw new InvalidOperationException(key);
}
