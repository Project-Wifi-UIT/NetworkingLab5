using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace EmailClient;

// Dữ liệu tóm tắt của một dòng trong inbox. UID xác định thư trong thư mục IMAP.
internal sealed record MailRow(UniqueId Id, string From, string Subject, DateTimeOffset Date);

internal sealed class GmailSession : IDisposable
{
    private const int NetworkTimeoutMilliseconds = 20_000;
    private readonly ImapClient imap = new() { Timeout = NetworkTimeoutMilliseconds };

    // Giữ App Password trong phiên để dùng khi mở kết nối SMTP.
    private readonly string appPassword;
    private IMailFolder Inbox => imap.Inbox;

    private GmailSession(MailboxAddress account, string appPassword)
    {
        Account = account;
        this.appPassword = appPassword;
    }

    public MailboxAddress Account { get; }
    public bool IsConnected => imap.IsConnected && imap.IsAuthenticated;

    public static async Task<GmailSession> LoginAsync(string email, string password, CancellationToken ct)
    {
        if (!MailboxAddress.TryParse(email.Trim(), out var account))
            throw new ArgumentException("Địa chỉ email không hợp lệ.");

        // Google có thể hiển thị mã thành các nhóm cách nhau bằng khoảng trắng.
        password = string.Concat(password.Where(c => !char.IsWhiteSpace(c)));
        if (password.Length != 16)
            throw new ArgumentException("Hãy nhập App Password gồm 16 ký tự.");

        var session = new GmailSession(account, password);
        try
        {
            // Cổng 993 bắt đầu TLS ngay khi kết nối. Xác thực tài khoản diễn ra bên trong TLS.
            await session.imap.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect, ct);
            await session.imap.AuthenticateAsync(account.Address, password, ct);
            await session.Inbox.OpenAsync(FolderAccess.ReadOnly, ct);
            return session;
        }
        catch
        {
            // Đóng kết nối nếu bất kỳ bước đăng nhập nào thất bại.
            session.Dispose();
            throw;
        }
    }

    public async Task<UniqueId[]> ListIdsAsync(CancellationToken ct)
    {
        // NOOP cập nhật trạng thái thư mục đang mở. UID giúp mở đúng thư dù thứ tự thay đổi.
        await imap.NoOpAsync(ct);
        return (await Inbox.SearchAsync(SearchQuery.All, ct)).OrderByDescending(id => id.Id).ToArray();
    }

    public async Task<MailRow[]> ListAsync(UniqueId[] ids, CancellationToken ct)
    {
        if (ids.Length == 0)
            return [];

        // Envelope chứa thông tin dùng để vẽ danh sách. Khi mở thư mới tải nội dung.
        var messages = await Inbox.FetchAsync(ids, MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope, ct);
        return messages.Where(m => m.Envelope is not null && ids.Contains(m.UniqueId))
            .OrderByDescending(m => m.UniqueId.Id)
            .Select(m => new MailRow(m.UniqueId, m.Envelope!.From.ToString(),
                m.Envelope.Subject ?? "(Không có tiêu đề)", m.Envelope.Date ?? DateTimeOffset.MinValue))
            .ToArray();
    }

    public Task<MimeMessage> ReadAsync(UniqueId id, CancellationToken ct) => Inbox.GetMessageAsync(id, ct);

    public async Task SendAsync(MimeMessage message, CancellationToken ct)
    {
        // SMTP có kết nối và xác thực riêng. Chỉ mở kết nối khi người dùng bấm Gửi.
        using var smtp = new SmtpClient { Timeout = NetworkTimeoutMilliseconds };
        await smtp.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect, ct);
        await smtp.AuthenticateAsync(Account.Address, appPassword, ct);
        await smtp.SendAsync(message, ct);
        // SendAsync đã được máy chủ chấp nhận. Dispose đóng kết nối ngay cả khi có lỗi.
    }

    public async Task LogoutAsync(CancellationToken ct)
    {
        if (imap.IsConnected)
            await imap.DisconnectAsync(true, ct);
    }

    public void Dispose() => imap.Dispose();
}
