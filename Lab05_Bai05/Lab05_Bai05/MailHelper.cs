using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;

namespace Lab05_Bai05;

public class KetQuaTaiMail
{
    public int SoEmailDaDoc { get; set; }
    public int SoMonMoi { get; set; }
    public int SoMonTrung { get; set; }
}

public static class MailHelper
{
    public static KetQuaTaiMail TaiDongGopTuEmail(
        string imapHost, int imapPort, bool useSsl,
        string email, string password, FoodDb db)
    {
        var kq = new KetQuaTaiMail();

        using var client = new ImapClient();
        client.Connect(imapHost, imapPort, useSsl);
        client.Authenticate(email, password);

        var inbox = client.Inbox;
        inbox.Open(FolderAccess.ReadWrite);

        // Chỉ lấy các email CHƯA ĐỌC để tránh tải lặp lại
        var uids = inbox.Search(SearchQuery.NotSeen);
        foreach (var uid in uids)
        {
            var message = inbox.GetMessage(uid);
            string title = (message.Subject ?? "").Trim();

            if (!title.Equals("Đóng góp món ăn", StringComparison.OrdinalIgnoreCase))
                continue;

            // Lấy tên người đóng góp; nếu trống thì mặc định "Người ẩn danh"
            string nguoiDongGop = LayTenNguoiGui(message);
            string body = message.TextBody ?? "";

            string[] lines = body.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                int sep = line.IndexOf(';');
                if (sep <= 0 || sep >= line.Length - 1) continue;

                string tenMon = line.Substring(0, sep).Trim();
                string hinhAnh = line.Substring(sep + 1).Trim();
                if (tenMon == "" || hinhAnh == "") continue;

                if (db.ThemMonAn(tenMon, hinhAnh, nguoiDongGop))
                    kq.SoMonMoi++;
                else
                    kq.SoMonTrung++;
            }

            // Đánh dấu email đã đọc sau khi tải xong
            inbox.AddFlags(uid, MessageFlags.Seen, true);
            kq.SoEmailDaDoc++;
        }

        client.Disconnect(true);
        return kq;
    }

    public static string LayTenNguoiGui(MimeMessage message)
    {
        var sender = message.From.Mailboxes.FirstOrDefault();
        if (sender == null || string.IsNullOrWhiteSpace(sender.Name))
            return "Người ẩn danh";
        return sender.Name.Trim();
    }
}
