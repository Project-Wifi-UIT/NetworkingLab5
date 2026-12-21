namespace Task_4;

public partial class RapChieuPhim_Server
{
    private void ConfigureMail(object? sender, EventArgs e)
    {
        using var dialog = new MailAccountForm(gmail?.Address);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        gmail = dialog.Account;
        btnMail.Text = gmail == null ? "Tài khoản gửi mail" : "Gmail • Đổi tài khoản";
        GhiLog(gmail == null ? "Đang dùng cấu hình SMTP mặc định."
            : "Đã chọn Gmail cho phiên này. Xác thực khi gửi thư.");
    }
}

internal sealed class MailAccountForm : Form
{
    private readonly TextBox address = new() { PlaceholderText = "ten@gmail.com" };
    private readonly TextBox password = new() { UseSystemPasswordChar = true, MaxLength = 32 };
    internal GmailAccount? Account { get; private set; }

    internal MailAccountForm(string? current)
    {
        Text = "Tài khoản gửi mail";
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
        var apply = new Button { Text = "Áp dụng", Bounds = new(319, 222, 111, 36) };
        var cancel = new Button { Text = "Hủy", Bounds = new(228, 222, 82, 36), DialogResult = DialogResult.Cancel };
        var reset = new Button { Text = "Dùng cấu hình mặc định", Bounds = new(20, 222, 198, 36),
            DialogResult = DialogResult.OK };
        Controls.AddRange([
            new Label { Text = "Gmail của rạp", AutoSize = true, Location = new(18, 15) }, address,
            new Label { Text = "Mật khẩu ứng dụng Google (16 ký tự)", AutoSize = true, Location = new(18, 80) }, password,
            new Label { Text = "Tài khoản chỉ dùng trong phiên Server này. Cấu hình mặc định dùng biến môi trường hoặc lưu bản xem trước nếu chưa có SMTP.",
                Bounds = new(18, 146, 414, 70) }, reset, cancel, apply
        ]);
        AcceptButton = apply;
        CancelButton = cancel;
        apply.Click += (_, _) =>
        {
            string user = address.Text.Trim();
            string secret = password.Text.Replace(" ", "");
            if (!TicketEmail.ValidAddress(user) || secret.Length != 16 || secret.Any(char.IsWhiteSpace))
            {
                MessageBox.Show(this, "Kiểm tra email và mật khẩu ứng dụng Google gồm 16 ký tự.");
                return;
            }
            Account = new GmailAccount(user, secret);
            DialogResult = DialogResult.OK;
        };
        FormClosed += (_, _) => password.Clear();
    }
}
