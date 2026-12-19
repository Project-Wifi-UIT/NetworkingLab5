using Microsoft.Data.Sqlite;

namespace Lab05_Bai05;

public class MonAn
{
    public int Id { get; set; }
    public string TenMonAn { get; set; } = "";
    public string HinhAnh { get; set; } = "";
    public string NguoiDongGop { get; set; } = "Người ẩn danh";
}

public class FoodDb
{
    private readonly string _connStr;

    public FoodDb(string? dbPath = null)
    {
        string path = dbPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "homnayangi.db");
        _connStr = $"Data Source={path}";
        TaoBangNeuChuaCo();
    }

    private void TaoBangNeuChuaCo()
    {
        using var conn = new SqliteConnection(_connStr);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS MonAn (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TenMonAn TEXT NOT NULL,
                HinhAnh TEXT NOT NULL,
                NguoiDongGop TEXT NOT NULL,
                UNIQUE(TenMonAn, HinhAnh)
            );";
        cmd.ExecuteNonQuery();
    }

    // Trả về true nếu thêm mới, false nếu món ăn đã có trong CSDL
    public bool ThemMonAn(string tenMon, string hinhAnh, string nguoiDongGop)
    {
        if (string.IsNullOrWhiteSpace(nguoiDongGop))
            nguoiDongGop = "Người ẩn danh";

        using var conn = new SqliteConnection(_connStr);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT OR IGNORE INTO MonAn (TenMonAn, HinhAnh, NguoiDongGop)
            VALUES (@ten, @anh, @nguoi);";
        cmd.Parameters.AddWithValue("@ten", tenMon.Trim());
        cmd.Parameters.AddWithValue("@anh", hinhAnh.Trim());
        cmd.Parameters.AddWithValue("@nguoi", nguoiDongGop.Trim());

        return cmd.ExecuteNonQuery() > 0;
    }

    public List<MonAn> LayTatCa()
    {
        var ds = new List<MonAn>();
        using var conn = new SqliteConnection(_connStr);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, TenMonAn, HinhAnh, NguoiDongGop FROM MonAn ORDER BY Id DESC;";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            ds.Add(new MonAn
            {
                Id = r.GetInt32(0),
                TenMonAn = r.GetString(1),
                HinhAnh = r.GetString(2),
                NguoiDongGop = r.GetString(3)
            });
        }
        return ds;
    }

    public MonAn? LayNgauNhien()
    {
        using var conn = new SqliteConnection(_connStr);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, TenMonAn, HinhAnh, NguoiDongGop FROM MonAn ORDER BY RANDOM() LIMIT 1;";

        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new MonAn
        {
            Id = r.GetInt32(0),
            TenMonAn = r.GetString(1),
            HinhAnh = r.GetString(2),
            NguoiDongGop = r.GetString(3)
        };
    }
}
