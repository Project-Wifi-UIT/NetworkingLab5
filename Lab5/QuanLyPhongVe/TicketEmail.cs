using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task_4;

internal static class TicketEmail
{
    internal static bool ValidAddress(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 254 &&
        !value.Any(char.IsControl) && MailboxAddress.TryParse(value, out var mailbox) &&
        mailbox.Address == value && value.Contains('@');

    internal static bool ValidPoster(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
        && uri.UserInfo.Length == 0;

    internal static async Task<string> SendAsync(TicketInvoice invoice, string email, string poster)
    {
        string? host = Environment.GetEnvironmentVariable("CINEMA_SMTP_HOST");
        bool preview = string.IsNullOrWhiteSpace(host);
        string from = preview ? "cinema@example.invalid" : Required("CINEMA_SMTP_USER");
        using var message = new MimeMessage();
        message.From.Add(new MailboxAddress("OEC Movie Theatre", from));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "OEC Movie Theatre | Xác nhận đặt vé";
        string seats = string.Join(", ", invoice.Seats.Select(s => s.Seat));
        const string wish = "Chúc bạn xem phim vui vẻ!";
        string url = WebUtility.HtmlEncode(poster);
        var body = new BodyBuilder
        {
            TextBody = $"Xin chào {invoice.Customer},\nPhim: {invoice.Title}\nPhòng: {invoice.Room}\nGhế: {seats}\nPoster: {poster}\n{wish}",
            HtmlBody = $"""
                <div style="max-width:480px;margin:auto;font:16px Arial;color:#162347">
                  <p>OEC Movie Theatre · Xác nhận đặt vé</p>
                  <h2>{WebUtility.HtmlEncode(invoice.Title)}</h2>
                  <p>Xin chào {WebUtility.HtmlEncode(invoice.Customer)}, bạn đã thanh toán thành công.</p>
                  <p><b>Phòng {invoice.Room} · Ghế {WebUtility.HtmlEncode(seats)}</b></p>
                  <a href="{url}"><img width="240" src="{url}" alt="Xem poster phim"></a>
                  <p>{wish}</p>
                </div>
                """
        };
        message.Body = body.ToMessageBody();

        if (preview)
        {
            string folder = Path.Combine(Path.GetDirectoryName(FilmDatabase.DefaultPath)!, "Preview");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, $"{invoice.Id:N}.eml");
            await message.WriteToAsync(path);
            return $"Chưa cấu hình SMTP. Chỉ lưu bản xem trước tại {path}";
        }

        int port = int.Parse(Environment.GetEnvironmentVariable("CINEMA_SMTP_PORT") ?? "587");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host!, port, port == 465 ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls, timeout.Token);
        await smtp.AuthenticateAsync(from, Required("CINEMA_SMTP_PASSWORD"), timeout.Token);
        await smtp.SendAsync(message, timeout.Token);
        return "Máy chủ SMTP đã nhận email xác nhận.";
    }

    private static string Required(string key) =>
        Environment.GetEnvironmentVariable(key) ?? throw new InvalidOperationException(key);
}
