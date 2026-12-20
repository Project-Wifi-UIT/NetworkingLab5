using MimeKit;

namespace EmailClient;

internal sealed class ComposeForm : Form
{
    private readonly TextBox to = new() { Dock = DockStyle.Fill };
    private readonly TextBox subject = new() { Dock = DockStyle.Fill };
    private readonly TextBox body = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true };
    private readonly ListBox files = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true };
    private readonly Label status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button add = new() { Text = "Thêm tệp", AutoSize = true };
    private readonly Button remove = new() { Text = "Bỏ tệp đã chọn", AutoSize = true };
    private readonly Button send = new() { Text = "Gửi thư", AutoSize = true };
    private readonly GmailSession session;
    private readonly MimeMessage? original;
    private bool sending;

    public ComposeForm(GmailSession session, MimeMessage? original)
    {
        this.session = session;
        this.original = original;
        Text = original is null ? "Soạn thư mới" : "Trả lời thư";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(710, 530);
        MinimumSize = new Size(600, 420);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(239, 244, 249);
        InboxForm.StyleAction(add);
        InboxForm.StyleAction(remove);
        InboxForm.StyleAction(send, primary: true);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(14) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        Controls.Add(layout);

        AddRow(layout, 0, "Đến", to);
        AddRow(layout, 1, "Tiêu đề", subject);
        AddRow(layout, 2, "Nội dung", body);
        AddRow(layout, 3, "Đính kèm", files);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        actions.Controls.AddRange([add, remove]);
        layout.Controls.Add(actions, 1, 4);
        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.Controls.Add(status, 0, 0);
        layout.Controls.Add(footer, 0, 5);
        layout.SetColumnSpan(footer, 2);
        footer.Controls.Add(send, 1, 0);
        send.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        status.AutoEllipsis = true;

        if (original is not null)
        {
            to.Text = (original.ReplyTo.Count > 0 ? original.ReplyTo : original.From).ToString();
            string originalSubject = original.Subject ?? "";
            subject.Text = originalSubject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
                ? originalSubject : $"Re: {originalSubject}";
        }

        add.Click += (_, _) => ChooseFiles();
        remove.Click += (_, _) =>
        {
            if (files.SelectedIndex >= 0)
                files.Items.RemoveAt(files.SelectedIndex);
        };
        send.Click += async (_, _) => await SendAsync();
    }

    private static void AddRow(TableLayoutPanel layout, int row, string title, Control field)
    {
        layout.Controls.Add(new Label { Text = title, AutoSize = true }, 0, row);
        layout.Controls.Add(field, 1, row);
    }

    private void ChooseFiles()
    {
        using var picker = new OpenFileDialog { Multiselect = true, CheckFileExists = true };
        if (picker.ShowDialog(this) != DialogResult.OK)
            return;

        // Cùng đường dẫn có thể khác chữ hoa/chữ thường trên Windows.
        foreach (string path in picker.FileNames)
            if (!files.Items.Cast<string>().Contains(path, StringComparer.OrdinalIgnoreCase))
                files.Items.Add(path);
    }

    private async Task SendAsync()
    {
        if (sending)
            return;

        sending = true;
        send.Enabled = add.Enabled = remove.Enabled = to.Enabled = subject.Enabled = body.Enabled = false;
        status.Text = "Đang chuẩn bị thư…";
        try
        {
            // Đọc các Control trên UI thread trước khi chuyển việc đọc file sang nền.
            string recipient = to.Text;
            string subjectText = subject.Text;
            string bodyText = body.Text;
            string[] paths = files.Items.Cast<string>().ToArray();
            var message = await Task.Run(() => MessageContent.Build(
                session.Account, recipient, subjectText, bodyText, paths, original));
            status.Text = "Đang gửi tới Gmail…";
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));
            await session.SendAsync(message, timeout.Token);
            sending = false;
            // Hộp thoại dùng kết quả OK để báo về InboxForm sau khi SMTP chấp nhận thư.
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            status.Text = ex switch
            {
                MailKit.Security.AuthenticationException => "SMTP từ chối xác thực. Kiểm tra App Password.",
                OperationCanceledException => "Hết thời gian chờ. Kiểm tra mục Đã gửi trước khi gửi lại.",
                IOException => "Lỗi đọc tệp hoặc kết nối. Nếu đã bắt đầu gửi, hãy kiểm tra mục Đã gửi.",
                _ => ex.Message
            };
        }
        finally
        {
            sending = false;
            send.Enabled = add.Enabled = remove.Enabled = to.Enabled = subject.Enabled = body.Enabled = true;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (sending)
            e.Cancel = true;
    }
}
