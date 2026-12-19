using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace Task_4;

// path là đường dẫn file SQLite lưu danh mục phim trên máy chạy Server.
internal sealed class FilmDatabase(string path)
{
    internal static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Lab5Cinema", "films.db");

    // Đọc lại danh mục đã lưu. Phim chưa có giá và phòng vẫn xuất hiện trong danh mục.
    internal MovieSummary[] Load()
    {
        if (!File.Exists(path))
            return [];

        using SqliteConnection connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Title, PosterUrl, DetailUrl, BasePrice, Rooms
            FROM Films
            ORDER BY Title
            """;
        using var reader = command.ExecuteReader();
        var movies = new List<MovieSummary>();
        while (reader.Read())
        {
            movies.Add(new MovieSummary(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : decimal.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                reader.IsDBNull(4) ? null : JsonSerializer.Deserialize<int[]>(reader.GetString(4))));
        }

        return movies.ToArray();
    }

    /// <summary>Thêm phim mới hoặc cập nhật phim đã có theo tên.</summary>
    /// <param name="movies">Danh sách phim đã kiểm tra. Giá và phòng đang lưu được giữ nếu phim nhập chưa có hai thông tin này.</param>
    internal void Save(IEnumerable<MovieSummary> movies)
    {
        using SqliteConnection connection = Open();
        // Ghi cả danh sách trong một giao dịch. Dữ liệu chỉ được lưu sau khi tất cả phim đều ghi thành công.
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Films (TitleKey, Title, PosterUrl, DetailUrl, BasePrice, Rooms)
            VALUES ($key, $title, $poster, $detail, $price, $rooms)
            ON CONFLICT (TitleKey) DO UPDATE SET
                PosterUrl = COALESCE(NULLIF(excluded.PosterUrl, ''), Films.PosterUrl),
                DetailUrl = COALESCE(NULLIF(excluded.DetailUrl, ''), Films.DetailUrl),
                BasePrice = COALESCE(excluded.BasePrice, Films.BasePrice),
                Rooms = COALESCE(excluded.Rooms, Films.Rooms)
            """;
        var key = command.Parameters.Add("$key", SqliteType.Text);
        var title = command.Parameters.Add("$title", SqliteType.Text);
        var poster = command.Parameters.Add("$poster", SqliteType.Text);
        var detail = command.Parameters.Add("$detail", SqliteType.Text);
        var price = command.Parameters.Add("$price", SqliteType.Text);
        var rooms = command.Parameters.Add("$rooms", SqliteType.Text);

        foreach (MovieSummary movie in movies)
        {
            key.Value = movie.Title.ToUpperInvariant();
            title.Value = movie.Title;
            poster.Value = movie.PosterUrl ?? "";
            detail.Value = movie.DetailUrl ?? "";
            price.Value = (object?)movie.BasePrice?.ToString(CultureInfo.InvariantCulture) ?? DBNull.Value;
            rooms.Value = movie.Rooms is null ? DBNull.Value : JsonSerializer.Serialize(movie.Rooms);
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private SqliteConnection Open()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Pooling = false
        }.ToString());
        try
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Films (
                    TitleKey TEXT PRIMARY KEY,
                    Title TEXT NOT NULL,
                    PosterUrl TEXT NOT NULL,
                    DetailUrl TEXT NOT NULL,
                    BasePrice TEXT,
                    Rooms TEXT
                );
                """;
            command.ExecuteNonQuery();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
