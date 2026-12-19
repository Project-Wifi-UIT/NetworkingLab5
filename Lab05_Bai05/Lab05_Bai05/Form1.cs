namespace Lab05_Bai05;

public partial class Form1 : Form
{
    private static readonly HttpClient _http = new();
    private readonly FoodDb _db;
    private List<MonAn> _dsMonAn = new();

    public Form1(string? dbPath = null)
    {
        InitializeComponent();
        _db = new FoodDb(dbPath);
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        TaiDanhSachMonAn();
    }

    private void TaiDanhSachMonAn()
    {
        _dsMonAn = _db.LayTatCa();
        lvMonAn.Items.Clear();

        foreach (var mon in _dsMonAn)
        {
            var item = new ListViewItem(mon.TenMonAn);
            item.SubItems.Add(mon.NguoiDongGop);
            item.SubItems.Add(mon.HinhAnh);
            item.Tag = mon;
            lvMonAn.Items.Add(item);
        }

        lblTrangThai.Text = $"Tổng số món trong CSDL: {_dsMonAn.Count}";
    }

    private async void btnTaiMail_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string pass = txtPass.Text.Trim();
        string host = txtImap.Text.Trim();
        bool useSsl = chkSsl.Checked;

        if (email == "" || pass == "" || !int.TryParse(txtPort.Text.Trim(), out int port))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Email, Password và Port hợp lệ.");
            return;
        }

        btnTaiMail.Enabled = false;
        lblTrangThai.Text = "Đang tải email đóng góp...";

        try
        {
            var kq = await Task.Run(() =>
                MailHelper.TaiDongGopTuEmail(host, port, useSsl, email, pass, _db));

            TaiDanhSachMonAn();
            lblTrangThai.Text = $"Đã đọc {kq.SoEmailDaDoc} email (đã đánh dấu đọc) | Thêm mới: {kq.SoMonMoi} | Bỏ qua trùng: {kq.SoMonTrung}";
            MessageBox.Show(lblTrangThai.Text, "Hoàn tất");
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "Lỗi: " + ex.Message;
            MessageBox.Show("Lỗi kết nối email:\n" + ex.Message, "Lỗi");
        }
        finally
        {
            btnTaiMail.Enabled = true;
        }
    }

    private async void btnNgauNhien_Click(object? sender, EventArgs e)
    {
        var mon = _db.LayNgauNhien();
        if (mon == null)
        {
            MessageBox.Show("CSDL chưa có món ăn nào. Hãy tải từ Email trước.");
            return;
        }
        await HienThiMonAn(mon);
    }

    private async void lvMonAn_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lvMonAn.SelectedItems.Count == 0) return;
        if (lvMonAn.SelectedItems[0].Tag is MonAn mon)
        {
            await HienThiMonAn(mon);
        }
    }

    private async Task HienThiMonAn(MonAn mon)
    {
        lblTenMon.Text = "Món ăn: " + mon.TenMonAn;
        lblNguoiDongGop.Text = "Người đóng góp: " + mon.NguoiDongGop;

        picMonAn.Image?.Dispose();
        picMonAn.Image = null;

        try
        {
            if (mon.HinhAnh.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                byte[] data = await _http.GetByteArrayAsync(mon.HinhAnh);
                using var ms = new MemoryStream(data);
                picMonAn.Image = Image.FromStream(ms);
            }
            else if (File.Exists(mon.HinhAnh))
            {
                byte[] data = await File.ReadAllBytesAsync(mon.HinhAnh);
                using var ms = new MemoryStream(data);
                picMonAn.Image = Image.FromStream(ms);
            }
        }
        catch
        {
            lblTrangThai.Text = "Không tải được ảnh: " + mon.HinhAnh;
        }
    }
}
