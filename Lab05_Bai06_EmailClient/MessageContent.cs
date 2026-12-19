using HtmlAgilityPack;
using MimeKit;

namespace EmailClient;

internal static class MessageContent
{
    private const long MaxAttachmentBytes = 18 * 1024 * 1024;

    public static string ReadText(MimeMessage message)
    {
        string? plainText = message.TextBody;
        if (!string.IsNullOrWhiteSpace(plainText))
            return plainText;

        string? html = message.HtmlBody;
        if (string.IsNullOrWhiteSpace(html))
            return "(Thư không có nội dung văn bản.)";

        // Tách chữ ngay trong bộ nhớ. HTML của email không được nạp vào trình duyệt.
        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);
        foreach (var node in document.DocumentNode.SelectNodes("//head|//script|//style") ?? Enumerable.Empty<HtmlNode>())
            node.Remove();

        // Giữ các ngắt dòng thường gặp trước khi lấy InnerText.
        foreach (var node in document.DocumentNode.SelectNodes("//br|//p|//div|//li|//tr") ?? Enumerable.Empty<HtmlNode>())
            node.ParentNode?.InsertAfter(document.CreateTextNode(Environment.NewLine), node);

        return HtmlEntity.DeEntitize(document.DocumentNode.InnerText).Trim();
    }

    public static MimeMessage Build(MailboxAddress from, string to, string subject,
        string body, IReadOnlyList<string> attachmentPaths, MimeMessage? original)
    {
        if (!InternetAddressList.TryParse(to, out var recipients) || !recipients.Mailboxes.Any())
            throw new ArgumentException("Nhập địa chỉ người nhận hợp lệ, phân cách bằng dấu phẩy.");

        var message = new MimeMessage();
        message.From.Add(from);
        message.To.AddRange(recipients);
        message.Subject = subject.Trim();

        if (original is not null)
        {
            // In-Reply-To chỉ thư được trả lời trực tiếp. References giữ chuỗi ID
            // của các thư trước đó để ứng dụng mail có thể nhóm cuộc hội thoại.
            message.InReplyTo = original.MessageId;
            foreach (var reference in original.References)
                message.References.Add(reference);
            if (!string.IsNullOrWhiteSpace(original.MessageId) && !message.References.Contains(original.MessageId))
                message.References.Add(original.MessageId);
        }

        // MIME ghép phần văn bản và từng tệp thành các phần riêng của cùng một thư.
        long totalBytes = 0;
        var builder = new BodyBuilder { TextBody = body };
        foreach (string path in attachmentPaths)
        {
            using var stream = File.OpenRead(path);
            totalBytes += stream.Length;
            if (totalBytes > MaxAttachmentBytes)
                throw new ArgumentException("Tổng dung lượng tệp đính kèm vượt giới hạn 18 MiB của ứng dụng.");
            // Kiểm tra tổng kích thước trước khi cấp phát bộ nhớ để đọc tệp.
            var bytes = new byte[(int)stream.Length];
            stream.ReadExactly(bytes);
            builder.Attachments.Add(Path.GetFileName(path), bytes);
        }

        message.Body = builder.ToMessageBody();
        return message;
    }
}
