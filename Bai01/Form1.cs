using System;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MimeKit;

namespace Bai01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Trim();
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = rtbBody.Text;

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(toEmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ From, App Password và To!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            btnSend.Text = "Đang gửi...";

            try
            {
                using (var client = new SmtpClient())
                {
                    // Kết nối SMTP Gmail qua cổng 465 có bật SSL
                    await client.ConnectAsync("smtp.gmail.com", 465, true);
                    await client.AuthenticateAsync(fromEmail, appPassword);

                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress("", fromEmail));
                    message.To.Add(new MailboxAddress("", toEmail));
                    message.Subject = subject;
                    message.Body = new TextPart("plain")
                    {
                        Text = body
                    };

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Send";
            }
        }
    }
}
