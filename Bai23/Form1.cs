using System;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;

namespace Bai23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CauHinhListView();
        }

        internal void SelectProtocol(string mode)
        {
            if (mode is not ("--imap" or "--pop3")) return;
            bool imap = mode == "--imap";
            Text = imap ? "Bài 2 · IMAP" : "Bài 3 · POP3";
            btnLoginIMAP.Visible = imap;
            btnLoginPOP.Visible = !imap;
            btnLoginPOP.Location = btnLoginIMAP.Location;
            AcceptButton = imap ? btnLoginIMAP : btnLoginPOP;
        }

        private void CauHinhListView()
        {
            lvEmails.View = View.Details;
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Columns.Clear();
            lvEmails.Columns.Add("Email (Subject)", 300);
            lvEmails.Columns.Add("From", 220);
            lvEmails.Columns.Add("Thời gian", 150);
        }

        private async void btnLoginIMAP_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Email và App Password!");
                return;
            }

            KhoaNut(false);
            lvEmails.Items.Clear();

            try
            {
                using (var client = new ImapClient())
                {
                    await client.ConnectAsync("imap.gmail.com", 993, true);
                    await client.AuthenticateAsync(email, password);

                    var inbox = client.Inbox ?? throw new InvalidOperationException("Không tìm thấy hộp thư đến.");
                    await inbox.OpenAsync(FolderAccess.ReadOnly);

                    lblTotal.Text = inbox.Count.ToString();
                    lblRecent.Text = inbox.Recent.ToString();

                    // Lấy tối đa 20 thư mới nhất
                    int limit = Math.Min(inbox.Count, 20);
                    for (int i = inbox.Count - 1; i >= inbox.Count - limit; i--)
                    {
                        var message = await inbox.GetMessageAsync(i);
                        var row = new ListViewItem(message.Subject ?? "(Không có tiêu đề)");
                        row.SubItems.Add(message.From.ToString());
                        row.SubItems.Add(message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));
                        lvEmails.Items.Add(row);
                    }

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi IMAP: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                KhoaNut(true);
            }
        }

        private async void btnLoginPOP_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Replace(" ", "").Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Email và App Password!");
                return;
            }

            KhoaNut(false);
            lvEmails.Items.Clear();

            try
            {
                using (var client = new Pop3Client())
                {
                    await client.ConnectAsync("pop.gmail.com", 995, true);
                    await client.AuthenticateAsync(email, password);

                    int total = client.Count;
                    lblTotal.Text = total.ToString();
                    lblRecent.Text = "N/A (POP3)";

                    // Lấy tối đa 20 thư mới nhất
                    int limit = Math.Min(total, 20);
                    for (int i = total - 1; i >= total - limit; i--)
                    {
                        var message = await client.GetMessageAsync(i);
                        var row = new ListViewItem(message.Subject ?? "(Không có tiêu đề)");
                        row.SubItems.Add(message.From.ToString());
                        row.SubItems.Add(message.Date.LocalDateTime.ToString("dd/MM/yyyy HH:mm"));
                        lvEmails.Items.Add(row);
                    }

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi POP3: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                KhoaNut(true);
            }
        }

        private void KhoaNut(bool enable)
        {
            btnLoginIMAP.Enabled = enable;
            btnLoginPOP.Enabled = enable;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
