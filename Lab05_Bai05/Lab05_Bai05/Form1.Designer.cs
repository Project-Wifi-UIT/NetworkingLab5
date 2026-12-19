#nullable enable
namespace Lab05_Bai05;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPass = null!;
    private TextBox txtPass = null!;
    private Label lblImap = null!;
    private TextBox txtImap = null!;
    private Label lblPort = null!;
    private TextBox txtPort = null!;
    private CheckBox chkSsl = null!;
    private Button btnTaiMail = null!;

    private Label lblDanhSach = null!;
    private ListView lvMonAn = null!;
    private ColumnHeader colTenMon = null!;
    private ColumnHeader colNguoiDongGop = null!;
    private ColumnHeader colHinhAnh = null!;

    private Button btnNgauNhien = null!;
    private Label lblTenMon = null!;
    private Label lblNguoiDongGop = null!;
    private PictureBox picMonAn = null!;
    private Label lblTrangThai = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPass = new Label();
        txtPass = new TextBox();
        lblImap = new Label();
        txtImap = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        chkSsl = new CheckBox();
        btnTaiMail = new Button();

        lblDanhSach = new Label();
        lvMonAn = new ListView();
        colTenMon = new ColumnHeader();
        colNguoiDongGop = new ColumnHeader();
        colHinhAnh = new ColumnHeader();

        btnNgauNhien = new Button();
        lblTenMon = new Label();
        lblNguoiDongGop = new Label();
        picMonAn = new PictureBox();
        lblTrangThai = new Label();

        ((System.ComponentModel.ISupportInitialize)picMonAn).BeginInit();
        SuspendLayout();

        // Hàng 1: Email & Password
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(16, 18);
        lblEmail.Text = "Email:";

        txtEmail.Location = new Point(78, 15);
        txtEmail.Size = new Size(210, 23);

        lblPass.AutoSize = true;
        lblPass.Location = new Point(304, 18);
        lblPass.Text = "Mật khẩu:";

        txtPass.Location = new Point(392, 15);
        txtPass.Size = new Size(200, 23);
        txtPass.UseSystemPasswordChar = true;

        btnTaiMail.Location = new Point(610, 13);
        btnTaiMail.Size = new Size(165, 28);
        btnTaiMail.Text = "Tải từ Email";
        btnTaiMail.UseVisualStyleBackColor = true;
        btnTaiMail.Click += btnTaiMail_Click;

        // Hàng 2: IMAP Server, Port, SSL
        lblImap.AutoSize = true;
        lblImap.Location = new Point(16, 50);
        lblImap.Text = "IMAP:";

        txtImap.Location = new Point(78, 47);
        txtImap.Size = new Size(210, 23);
        txtImap.Text = "imap.gmail.com";

        lblPort.AutoSize = true;
        lblPort.Location = new Point(304, 50);
        lblPort.Text = "Port:";

        txtPort.Location = new Point(392, 47);
        txtPort.Size = new Size(75, 23);
        txtPort.Text = "993";

        chkSsl.AutoSize = true;
        chkSsl.Checked = true;
        chkSsl.Location = new Point(485, 49);
        chkSsl.Text = "SSL";

        // Bên trái: ListView danh sách món ăn
        lblDanhSach.AutoSize = true;
        lblDanhSach.Location = new Point(16, 86);
        lblDanhSach.Text = "Danh sách món ăn trong CSDL:";

        colTenMon.Text = "Tên món ăn";
        colTenMon.Width = 155;
        colNguoiDongGop.Text = "Người đóng góp";
        colNguoiDongGop.Width = 135;
        colHinhAnh.Text = "Hình ảnh";
        colHinhAnh.Width = 120;

        lvMonAn.Columns.AddRange(new[] { colTenMon, colNguoiDongGop, colHinhAnh });
        lvMonAn.FullRowSelect = true;
        lvMonAn.GridLines = true;
        lvMonAn.Location = new Point(16, 110);
        lvMonAn.Size = new Size(416, 330);
        lvMonAn.View = View.Details;
        lvMonAn.SelectedIndexChanged += lvMonAn_SelectedIndexChanged;

        // Bên phải: Kết quả chọn ngẫu nhiên
        btnNgauNhien.Location = new Point(450, 110);
        btnNgauNhien.Size = new Size(325, 34);
        btnNgauNhien.Text = "Chọn ngẫu nhiên món ăn";
        btnNgauNhien.UseVisualStyleBackColor = true;
        btnNgauNhien.Click += btnNgauNhien_Click;

        lblTenMon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTenMon.Location = new Point(450, 154);
        lblTenMon.Size = new Size(325, 26);
        lblTenMon.Text = "Món ăn: (chưa chọn)";

        lblNguoiDongGop.Location = new Point(450, 184);
        lblNguoiDongGop.Size = new Size(325, 24);
        lblNguoiDongGop.Text = "Người đóng góp:";

        picMonAn.BorderStyle = BorderStyle.FixedSingle;
        picMonAn.Location = new Point(450, 214);
        picMonAn.Size = new Size(325, 226);
        picMonAn.SizeMode = PictureBoxSizeMode.Zoom;

        // Trạng thái phía dưới
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(16, 454);
        lblTrangThai.Text = "Sẵn sàng.";

        // Form1
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(792, 488);
        Controls.AddRange(new Control[]
        {
            lblEmail, txtEmail, lblPass, txtPass, btnTaiMail,
            lblImap, txtImap, lblPort, txtPort, chkSsl,
            lblDanhSach, lvMonAn,
            btnNgauNhien, lblTenMon, lblNguoiDongGop, picMonAn,
            lblTrangThai
        });
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 5 - Hôm nay ăn gì?";
        Load += Form1_Load;

        ((System.ComponentModel.ISupportInitialize)picMonAn).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
