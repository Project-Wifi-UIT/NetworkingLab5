namespace Task_4;

public partial class RapChieuPhim_Server
{
    private bool PreviewOnly => gmail == null &&
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CINEMA_SMTP_HOST"));

    private void UpdateMailStatus()
    {
        btnMail.Text = PreviewOnly ? "Kết nối Gmail" : gmail == null ? "Cấu hình SMTP" : "Gmail đã xác thực";
        GhiLog(PreviewOnly ? "Chưa kết nối email. Chỉ lưu tệp .eml. Bấm Kết nối Gmail để gửi thư."
            : gmail == null ? "Dùng SMTP từ biến môi trường. Xác thực khi gửi."
            : "Đăng nhập Gmail thành công. Server sẽ gửi QR và biên lai qua email.");
    }

    private void ConfigureMail(object? sender, EventArgs e)
    {
        using var dialog = new MailAccountForm(gmail?.Address);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        gmail = dialog.Account;
        UpdateMailStatus();
    }
}

internal sealed class MailAccountForm : Form
{
    private readonly TextBox address = new() { PlaceholderText = "ten@gmail.com" };
    private readonly TextBox password = new() { UseSystemPasswordChar = true, MaxLength = 32 };
    internal GmailAccount? Account { get; private set; }

    internal MailAccountForm(string? current)
    {
        Text = "Nhân viên • Đăng nhập Gmail";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(450, 280);
        address.Text = current ?? "";
        address.Bounds = new Rectangle(20, 42, 410, 29);
        password.Bounds = new Rectangle(20, 107, 410, 29);
        var apply = new Button { Text = "Đăng nhập", Bounds = new(319, 222, 111, 36) };
        var cancel = new Button { Text = "Hủy", Bounds = new(228, 222, 82, 36), DialogResult = DialogResult.Cancel };
        var reset = new Button { Text = "Dùng cấu hình mặc định", Bounds = new(20, 222, 198, 36),
            DialogResult = DialogResult.OK };
        var status = new Label { Text = "Đăng nhập Gmail để gửi thư trong phiên Server này. Kiểm tra kết nối không gửi email.",
            Bounds = new(18, 146, 414, 70) };
        Controls.AddRange([
            new Label { Text = "Gmail gửi vé của nhân viên", AutoSize = true, Location = new(18, 15) }, address,
            new Label { Text = "App Password của Google (16 ký tự)", AutoSize = true, Location = new(18, 80) }, password,
            status, reset, cancel, apply
        ]);
        AcceptButton = apply;
        CancelButton = cancel;
        CancellationTokenSource? pending = null;
        apply.Click += async (_, _) =>
        {
            string user = address.Text.Trim();
            string secret = password.Text.Replace(" ", "");
            if (!TicketEmail.ValidAddress(user) || secret.Length != 16 || secret.Any(char.IsWhiteSpace))
            {
                MessageBox.Show(this, "Kiểm tra email và mật khẩu ứng dụng Google gồm 16 ký tự.");
                return;
            }
            var candidate = new GmailAccount(user, secret);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            pending = timeout;
            apply.Enabled = reset.Enabled = address.Enabled = password.Enabled = false;
            status.Text = "Đang kết nối và đăng nhập Gmail…";
            try
            {
                await TicketEmail.VerifyAsync(candidate, timeout.Token);
                if (IsDisposed || !Visible) return;
                Account = candidate;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                if (!IsDisposed) status.Text = TicketEmail.Explain(ex);
            }
            finally
            {
                pending = null;
                if (!IsDisposed) apply.Enabled = reset.Enabled = address.Enabled = password.Enabled = true;
            }
        };
        FormClosed += (_, _) =>
        {
            pending?.Cancel();
            password.Clear();
        };
    }
}
