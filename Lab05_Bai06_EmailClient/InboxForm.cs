using MimeKit;

namespace EmailClient;

internal sealed class InboxForm : Form
{
    private const int PageSize = 50;
    private readonly TextBox email = new() { PlaceholderText = "ten@gmail.com" };
    private readonly TextBox password = new() { UseSystemPasswordChar = true };
    private readonly Button login = new() { Text = "Đăng nhập" };
    private readonly Button logout = new() { Text = "Đăng xuất", AutoSize = true };
    private readonly Button refresh = new() { Text = "Làm mới", AutoSize = true };
    private readonly Button older = new() { Text = "Tải thêm", AutoSize = true };

    private readonly Button compose = new() { Text = "Soạn thư", AutoSize = true };
    private readonly Button reply = new() { Text = "Trả lời", AutoSize = true };
    private readonly Label status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ListView list = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false };
    private readonly TextBox preview = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private static readonly Color Surface = Color.FromArgb(239, 244, 249);
    private static readonly Color Ink = Color.FromArgb(27, 43, 62);
    private static readonly Color Muted = Color.FromArgb(72, 91, 111);
    private static readonly Color Accent = Color.FromArgb(27, 88, 161);
    private readonly Label signInStatus = new() { Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.TopLeft };
    private readonly Panel signInView = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel mailboxView = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(18) };
    private readonly Label account = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, AutoEllipsis = true };
    private readonly Label subjectLine = new() { Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly Label messageDetails = new() { Dock = DockStyle.Fill, AutoEllipsis = true };
    private readonly Label attachmentLine = new() { Dock = DockStyle.Fill, AutoEllipsis = true };
    private GmailSession? session;
    private MimeMessage? openedMail;
    private MailKit.UniqueId[] inboxIds = [];
    private int nextPageIndex;
    private bool operationInProgress;

    public InboxForm()
    {
        Text = "Email Client | Lab 5 · Bài 6";
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Surface;
        ForeColor = Ink;
        Controls.Add(signInView);
        Controls.Add(mailboxView);
        Controls.Add(status);
        status.Dock = DockStyle.Bottom;
        status.Height = 36;
        status.Padding = new Padding(18, 0, 12, 0);
        status.ForeColor = Muted;
        BuildSignInView();
        BuildMailboxView();
        ResetReader();

        // Gắn các thao tác bàn phím và chuột vào cùng luồng xử lý của giao diện.
        login.Click += async (_, _) => await RunAsync("Đang đăng nhập…", LoginAsync);
        logout.Click += async (_, _) => await RunAsync("Đang đăng xuất…", LogoutAsync);
        refresh.Click += async (_, _) => await RunAsync("Đang tải hộp thư…", ReloadAsync);
        older.Click += async (_, _) => await RunAsync("Đang tải thêm thư…", AppendAsync);
        list.ItemActivate += async (_, _) => await OpenSelectedAsync();

        compose.Click += (_, _) => ShowComposer(null);
        reply.Click += (_, _) => ShowComposer(openedMail);
        AcceptButton = login;

        UpdateControls();
    }

    private void BuildSignInView()
    {
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7,
            BackColor = Color.White, Padding = new Padding(30, 22, 30, 12)
        };
        // Cột luôn theo bề rộng của cửa sổ đăng nhập, kể cả khi vừa chuyển từ hộp thư rộng.
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in new[] { 54, 23, 41, 23, 44, 43 })
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        signInView.Controls.Add(fields);

        fields.Controls.Add(Heading("Gmail", 22), 0, 0);
        fields.Controls.Add(new Label { Text = "Địa chỉ email", AutoSize = true }, 0, 1);
        email.Dock = DockStyle.Top;
        email.AccessibleName = "Địa chỉ email";
        fields.Controls.Add(email, 0, 2);
        fields.Controls.Add(new Label { Text = "App Password", AutoSize = true }, 0, 3);
        password.Dock = DockStyle.Top;
        password.AccessibleName = "App Password";
        fields.Controls.Add(password, 0, 4);

        login.Dock = DockStyle.Fill;
        login.Margin = new Padding(3, 0, 3, 3);
        StyleAction(login, primary: true);
        login.AutoSize = false;
        fields.Controls.Add(login, 0, 5);

        signInStatus.ForeColor = Muted;
        signInStatus.Margin = new Padding(3, 6, 3, 0);
        fields.Controls.Add(signInStatus, 0, 6);
    }

    private void UpdateWindowMode(bool signedIn)
    {
        // Chỉ đổi kích thước khi chuyển màn hình để giữ kích thước người dùng đã chỉnh trong hộp thư.
        FormBorderStyle targetStyle = signedIn ? FormBorderStyle.Sizable : FormBorderStyle.FixedDialog;
        if (FormBorderStyle == targetStyle)
            return;

        WindowState = FormWindowState.Normal;
        MinimumSize = Size.Empty;
        FormBorderStyle = targetStyle;
        MaximizeBox = signedIn;
        ClientSize = signedIn ? new Size(1180, 660) : new Size(412, 330);
        if (signedIn)
            MinimumSize = new Size(900, 480);
        if (Visible)
            CenterToScreen();
    }

    private void BuildMailboxView()
    {
        mailboxView.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        mailboxView.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        mailboxView.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(Heading("Hộp thư đến", 20), 0, 0);
        header.Controls.Add(account, 1, 0);
        StyleAction(logout);
        logout.Anchor = AnchorStyles.None;
        header.Controls.Add(logout, 2, 0);
        mailboxView.Controls.Add(header, 0, 0);

        StyleAction(compose, primary: true);
        StyleAction(refresh);
        StyleAction(older);
        StyleAction(reply);
        mailboxView.Controls.Add(CreateBar(compose, refresh, older), 0, 1);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill, Size = new Size(1100, 480), SplitterDistance = 560,
            SplitterWidth = 12, Panel1MinSize = 320, Panel2MinSize = 340
        };
        list.BorderStyle = BorderStyle.None;
        list.Activation = ItemActivation.Standard;
        list.Columns.Add("Người gửi");
        list.Columns.Add("Tiêu đề");
        list.Columns.Add("Ngày");
        list.Resize += (_, _) => ResizeColumns();
        split.Panel1.Controls.Add(list);

        var reader = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(16),
            BackColor = Color.White
        };
        reader.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        reader.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        reader.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        reader.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        reader.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        subjectLine.Font = new Font(Font.FontFamily, 15, FontStyle.Bold);
        subjectLine.TextAlign = ContentAlignment.MiddleLeft;
        messageDetails.ForeColor = attachmentLine.ForeColor = Muted;
        preview.BackColor = Color.White;
        preview.BorderStyle = BorderStyle.None;
        preview.AccessibleName = "Nội dung thư";
        reader.Controls.Add(subjectLine, 0, 0);
        reader.Controls.Add(messageDetails, 0, 1);
        reader.Controls.Add(attachmentLine, 0, 2);
        reader.Controls.Add(preview, 0, 3);
        reader.Controls.Add(CreateBar(reply), 0, 4);
        split.Panel2.Controls.Add(reader);
        mailboxView.Controls.Add(split, 0, 2);
        ResizeColumns();
    }

    private static Label Heading(string text, float size) => new()
    {
        Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", size, FontStyle.Bold)
    };

    internal static void StyleAction(Button button, bool primary = false)
    {
        button.AutoSize = true;
        button.Padding = new Padding(10, 2, 10, 2);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(197, 211, 226);
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.BackColor = primary ? Accent : Color.White;
        button.ForeColor = primary ? Color.White : Ink;
    }

    private static FlowLayoutPanel CreateBar(params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
        bar.Controls.AddRange(controls);
        return bar;
    }

    private void ResizeColumns()
    {
        int available = Math.Max(280, list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 3);
        list.Columns[0].Width = available * 31 / 100;
        list.Columns[2].Width = 124;
        list.Columns[1].Width = available - list.Columns[0].Width - list.Columns[2].Width;
    }

    private void ResetReader()
    {
        openedMail = null;
        subjectLine.Text = "Chưa mở thư";
        messageDetails.Text = "Kích đúp vào một thư hoặc chọn thư rồi nhấn Enter.";
        attachmentLine.Text = "";
        preview.Clear();
    }

    private async Task LoginAsync(CancellationToken ct)
    {
        var connectedSession = await GmailSession.LoginAsync(email.Text, password.Text, ct);
        // Phiên đã xác thực giữ thông tin cần cho SMTP. Xóa mật khẩu khỏi ô nhập.
        password.Clear();
        session = connectedSession;
        await ReloadAsync(ct);
    }

    private async Task LogoutAsync(CancellationToken ct)
    {
        try
        {
            await session!.LogoutAsync(ct);
        }
        finally
        {
            ClearSession();
            status.Text = "Đã đăng xuất.";
        }
    }

    private async Task ReloadAsync(CancellationToken ct)
    {
        var newIds = await session!.ListIdsAsync(ct);
        var firstPage = await session.ListAsync(newIds.Take(PageSize).ToArray(), ct);
        // Chỉ thay danh sách sau khi tải thành công để vẫn đọc được danh sách cũ nếu lỗi tạm thời.
        list.Items.Clear();
        ResetReader();
        inboxIds = newIds;
        nextPageIndex = Math.Min(inboxIds.Length, PageSize);
        AddRows(firstPage);
    }

    private async Task AppendAsync(CancellationToken ct)
    {
        var pageIds = inboxIds.Skip(nextPageIndex).Take(PageSize).ToArray();
        var rows = await session!.ListAsync(pageIds, ct);
        // Tiến theo số UID đã hỏi. Một thư có thể bị xóa khỏi Gmail giữa hai lần tải.
        nextPageIndex += pageIds.Length;
        AddRows(rows);
    }

    private void AddRows(MailRow[] rows)
    {
        list.BeginUpdate();
        try
        {
            foreach (MailRow row in rows)
            {
                string date = row.Date == DateTimeOffset.MinValue ? "" : row.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                // Tag gắn UID với chính dòng hiển thị để mở đúng thư sau khi thứ tự thay đổi.
                list.Items.Add(new ListViewItem([row.From, row.Subject, date]) { Tag = row.Id });
            }
        }
        finally
        {
            list.EndUpdate();
        }
        status.Text = list.Items.Count == 0 ? "Hộp thư đến trống." : $"Hộp thư đến · {list.Items.Count} thư đang hiển thị";
    }

    private Task OpenSelectedAsync()
    {
        if (list.SelectedItems.Count == 0 || list.SelectedItems[0].Tag is not MailKit.UniqueId id)
            return Task.CompletedTask;

        return RunAsync("Đang mở thư…", async ct =>
        {
            var message = await session!.ReadAsync(id, ct);
            // Tách nội dung HTML có thể tốn CPU. Quay lại UI thread sau await để cập nhật form.
            var body = await Task.Run(() => MessageContent.ReadText(message), ct);
            var attachments = message.Attachments.Select(part => part switch
            {
                MimePart file => file.FileName ?? "(Tệp chưa đặt tên)",
                MessagePart => "Thư đính kèm (.eml)",
                _ => "(Tệp chưa đặt tên)"
            }).ToArray();
            subjectLine.Text = string.IsNullOrWhiteSpace(message.Subject) ? "(Không có tiêu đề)" : message.Subject;
            messageDetails.Text = $"Từ  {message.From}\r\nĐến  {message.To}\r\n{message.Date.ToLocalTime():dd/MM/yyyy HH:mm}";
            attachmentLine.Text = attachments.Length == 0 ? "" : $"Đính kèm  {string.Join(", ", attachments)}";
            preview.Text = body;
            preview.SelectionStart = 0;
            preview.ScrollToCaret();
            openedMail = message;
            status.Text = "Đang xem thư đã mở.";
        });
    }

    private void ShowComposer(MimeMessage? original)
    {
        if (session is null)
            return;

        using var window = new ComposeForm(session, original);
        if (window.ShowDialog(this) == DialogResult.OK)
            status.Text = "Máy chủ SMTP đã chấp nhận thư.";
    }

    private async Task RunAsync(string progress, Func<CancellationToken, Task> action)
    {
        if (operationInProgress)
            return;

        // Mỗi phiên IMAP chỉ chạy một thao tác của form tại một thời điểm.
        operationInProgress = true;
        status.Text = progress;
        UpdateControls();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        try
        {
            await action(timeout.Token);
        }
        catch (Exception ex)
        {
            if (session is { IsConnected: false })
                ClearSession();

            status.Text = ex switch
            {
                MailKit.Security.AuthenticationException => "Gmail từ chối xác thực. Kiểm tra tài khoản và App Password.",
                OperationCanceledException => "Hết thời gian chờ. Hãy thử lại.",
                _ => ex.Message
            };
        }
        finally
        {
            operationInProgress = false;
            UpdateControls();
        }
    }

    private void UpdateControls()
    {
        bool signedIn = session is not null;
        login.Enabled = email.Enabled = password.Enabled = !operationInProgress && !signedIn;
        logout.Enabled = refresh.Enabled = compose.Enabled = list.Enabled = !operationInProgress && signedIn;
        older.Enabled = !operationInProgress && signedIn && nextPageIndex < inboxIds.Length;
        // Thu cửa sổ về kích thước đăng nhập trước khi hiện lại các ô nhập.
        UpdateWindowMode(signedIn);
        mailboxView.Visible = signedIn;
        status.Visible = signedIn;
        signInStatus.Text = signedIn ? "" : status.Text;
        signInView.Visible = !signedIn;
        account.Text = session?.Account.Address ?? "";
        AcceptButton = signedIn ? null : login;
        bool hasOpenedMail = openedMail is not null;
        reply.Visible = hasOpenedMail;
        reply.Enabled = !operationInProgress && signedIn && hasOpenedMail;
    }

    private void ClearSession()
    {
        session?.Dispose();
        session = null;
        inboxIds = [];
        nextPageIndex = 0;
        list.Items.Clear();
        ResetReader();
        password.Clear();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (operationInProgress)
            e.Cancel = true;
        if (!e.Cancel)
            session?.Dispose();
    }
}
