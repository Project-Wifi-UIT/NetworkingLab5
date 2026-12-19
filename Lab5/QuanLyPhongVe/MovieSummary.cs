using System;
using System.Collections.Generic;
using System.Text;

namespace Task_4
{
    // Thông tin lấy từ trang phim gồm tên, poster và đường dẫn chi tiết.
    // BasePrice và Rooms có thể để trống cho tới khi nhân viên cập nhật thông tin bán vé của rạp.
    public sealed record MovieSummary(
        string Title,
        string PosterUrl,
        string DetailUrl,
        decimal? BasePrice = null,
        int[]? Rooms = null);
}
