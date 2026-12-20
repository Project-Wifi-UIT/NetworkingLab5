using System.ComponentModel;
using System.Diagnostics;

namespace Lab05Menu;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LabMenu());
    }
}

internal sealed class LabMenu : Form
{
    private static readonly (string Title, string App, string Arguments)[] Tasks =
    [
        ("Gửi thư bằng SMTP", "Bai01", ""),
        ("Đọc thư bằng IMAP", "Bai23", "--imap"),
        ("Đọc thư bằng POP3", "Bai23", "--pop3"),
        ("Quản lý phòng vé", "QuanLyPhongVe", ""),
        ("Hôm nay ăn gì?", "Lab05_Bai05", ""),
        ("Ứng dụng email", "EmailClient", "")
    ];

    public LabMenu()
    {
        Text = "NT106 · Lab 05";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(648, 400);
        BackColor = Color.FromArgb(240, 245, 250);

        var header = new Panel { Bounds = new(0, 0, 648, 110), BackColor = Color.FromArgb(20, 39, 74) };
        header.Controls.Add(new Label
        {
            Text = "NT106     /     LAB 05", AutoSize = true, Location = new(25, 18),
            ForeColor = Color.FromArgb(115, 228, 213), Font = new Font("Segoe UI", 10, FontStyle.Bold)
        });
        header.Controls.Add(new Label
        {
            Text = "Gửi và nhận email trong C#", AutoSize = true, Location = new(22, 43),
            ForeColor = Color.White, Font = new Font("Segoe UI", 21, FontStyle.Bold)
        });
        Controls.Add(header);

        for (int i = 0; i < Tasks.Length; i++)
        {
            var task = Tasks[i];
            var button = new Button
            {
                Name = $"task{i + 1}", TabIndex = i, Text = $"0&{i + 1}    {task.Title}",
                Bounds = new(24 + i % 2 * 308, 134 + i / 2 * 84, 292, 72),
                Font = new Font("Segoe UI", 12, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0), FlatStyle = FlatStyle.Flat,
                ForeColor = header.BackColor, BackColor = Color.White, Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(204, 216, 231);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 245, 239);
            button.Click += (_, _) => Launch(task.App, task.Arguments);
            Controls.Add(button);
        }
    }

    private void Launch(string app, string arguments)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Exercises", app);
        try
        {
            using var process = Process.Start(new ProcessStartInfo(Path.Combine(folder, app + ".exe"), arguments)
            {
                WorkingDirectory = folder, UseShellExecute = false
            });
        }
        catch (Win32Exception ex)
        {
            MessageBox.Show(this, $"Không thể mở {app}. Hãy build lại Lab05Menu.\n{ex.Message}",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
