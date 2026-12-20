# NetworkingLab5

Mở `NetworkingLab5.slnx` trên Windows với .NET 10 SDK. Đặt **Lab05Menu** làm Startup Project rồi nhấn F5. Hoặc chạy từ thư mục gốc của repository bằng PowerShell.

```powershell
dotnet run --project Launcher/Lab05Menu.csproj
```

Mỗi nút mở một cửa sổ riêng. Có thể dùng Alt + số từ 1 đến 6. Menu vẫn mở khi đóng từng bài.

| Bài | Chức năng | Project |
| --- | --- | --- |
| 1 | Gửi thư bằng SMTP | Bai01 |
| 2 | Đọc thư bằng IMAP | Bai23 --imap |
| 3 | Đọc thư bằng POP3 | Bai23 --pop3 |
| 4 | Quản lý phòng vé | QuanLyPhongVe |
| 5 | Hôm nay ăn gì? | Lab05_Bai05 |
| 6 | Ứng dụng email | EmailClient |

Bài 2 và 3 dùng chung mã nguồn. Mở trực tiếp Bai23 không có tham số để xem cả hai giao thức.

Xem [hướng dẫn Bài 4](Lab5/README.md) để cấu hình SMTP và đặt vé. Đặt biến môi trường trước khi mở menu. Không lưu mật khẩu vào mã nguồn.

## Chạy bản Release

```powershell
dotnet build NetworkingLab5.slnx -c Release
.\Launcher\bin\Release\net10.0-windows\Lab05Menu.exe
```

Khi chép bản build sang máy khác, giữ nguyên thư mục `Exercises` cạnh menu và cài .NET 10 Desktop Runtime cùng WebView2 Runtime. Bài 5 lưu dữ liệu trong thư mục chạy của bài, hãy chọn nơi có quyền ghi.
