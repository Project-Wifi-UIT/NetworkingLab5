# Lab 5 · Bài 6 — Email Client

Ứng dụng WinForms C# cho Gmail. Hỗ trợ đăng nhập, đăng xuất, duyệt hộp thư đến, đọc thư, soạn, trả lời và gửi tệp đính kèm.

## Chạy trên Windows

Cài .NET 10 SDK hoặc mới hơn có thể build cho .NET 10. Mở project bằng Visual Studio hỗ trợ .NET 10 với workload **.NET desktop development**, hoặc mở PowerShell trong thư mục chứa project và chạy:

```powershell
dotnet restore .\EmailClient.csproj
dotnet run --project .\EmailClient.csproj
```

Lần đầu cần truy cập NuGet để tải MailKit và HtmlAgilityPack. Ngoài NuGet, mạng chạy ứng dụng cần kết nối được tới Gmail qua cổng 993 và 465.

Bật xác minh hai bước trong tài khoản Google. Tạo App Password tại https://myaccount.google.com/apppasswords và dán mã 16 ký tự vào ứng dụng. Nếu Google không hiển thị mục này, kiểm tra điều kiện tại https://support.google.com/accounts/answer/185833. Dùng tài khoản có hỗ trợ App Password để demo. Chương trình giữ mã trong bộ nhớ trong lúc cần xác thực và không ghi mã vào file.

## Đọc code theo chức năng

| Tệp | Nội dung |
| --- | --- |
| Program.cs | Khởi động WinForms và mở cửa sổ chính. |
| InboxForm.cs | Xử lý nút đăng nhập, đăng xuất, tải danh sách, mở thư và mở cửa sổ soạn. |
| ComposeForm.cs | Nhập người nhận, nội dung, chọn tệp và gửi. |
| GmailSession.cs | Giữ phiên IMAP, tải thư và mở phiên SMTP khi gửi. |
| MessageContent.cs | Trích văn bản từ thư và tạo cấu trúc MIME cho thư gửi. |

### 1. Từ nút Đăng nhập tới danh sách thư

`InboxForm.LoginAsync` gọi `GmailSession.LoginAsync`. MailKit kết nối `imap.gmail.com:993` bằng TLS, xác thực rồi mở `Inbox` với quyền chỉ đọc. `ListIdsAsync` lấy UID của các thư. `ListAsync` chỉ lấy envelope của một nhóm tối đa 50 UID để dựng bảng người gửi, tiêu đề và ngày. Nút **Tải thêm** xử lý nhóm UID kế tiếp, **Làm mới** lấy lại danh sách từ Gmail.

UID là số định danh của thư trong hộp thư đang mở. Lưu UID vào `Tag` của dòng giúp chương trình vẫn mở đúng thư nếu vị trí trong danh sách thay đổi. UID IMAP khác với header `Message-ID` của thư.

### 2. Từ dòng đã chọn tới phần đọc thư

Bấm đúp vào thư hoặc chọn thư rồi nhấn Enter. `ReadAsync` chuyển UID cho `GetMessageAsync` để tải cả thư. `MessageContent.ReadText` ưu tiên bản text thuần. Với thư chỉ có HTML, chương trình trích chữ để hiển thị trong TextBox. Khung đọc hiển thị tên tệp đính kèm nhận được. Chức năng đính kèm trong đề áp dụng khi gửi.

### 3. Từ cửa sổ soạn tới SMTP

`MessageContent.Build` kiểm tra người nhận, tạo `MimeMessage` và đưa nội dung cùng các tệp vào `BodyBuilder`. MIME mô tả các phần của thư để chương trình phía nhận tách được phần chữ và từng tệp. Ứng dụng giới hạn tổng dung lượng tệp gốc ở 18 MiB để chừa chỗ cho Base64 và header.

`SendAsync` mở kết nối thứ hai tới `smtp.gmail.com:465` qua TLS, xác thực và gửi thư. Thông báo thành công xuất hiện khi SMTP chấp nhận thư. Để chứng minh thư đã đến, kiểm tra hộp thư của người nhận.

### 4. Điều gì thay đổi khi bấm Trả lời?

Cửa sổ soạn lấy địa chỉ từ `Reply-To` nếu thư có trường đó, nếu không thì dùng `From`. Tiêu đề được thêm `Re:` khi cần. Hàm tạo thư gắn `In-Reply-To` và `References` dựa trên `Message-ID` thư gốc để ứng dụng nhận có thể nhóm cuộc trò chuyện. Sau đó thư đi qua cùng luồng SMTP với thư mới.

### 5. Vì sao dùng async/await?

Khi chờ Gmail trả dữ liệu, `await` nhường quyền chạy cho vòng lặp giao diện. WinForms vẫn vẽ cửa sổ trong lúc đợi. Các nút làm việc với IMAP tạm khóa để hai lệnh khỏi chạy đồng thời trên cùng kết nối. `Task.Run` xử lý đọc tệp đính kèm ngoài luồng giao diện. Khi đăng xuất, chương trình đóng kết nối và dọn danh sách cùng khung đọc.

## Kịch bản demo để ghi hình

1. Đăng nhập rồi chụp danh sách thư. Bấm **Làm mới**, và thử **Tải thêm** nếu có trên 50 thư.
2. Chọn một thư, mở và chụp khung đọc có người gửi, tiêu đề và nội dung.
3. Bấm **Trả lời** trong khung đọc, quan sát người nhận và tiền tố Re:, viết nội dung rồi gửi. Kiểm tra thư trả lời trong Gmail.
4. Bấm **Soạn thư**, gửi tiếng Việt kèm một tệp nhỏ tới địa chỉ bạn kiểm soát. Mở hộp thư người nhận và đối chiếu nội dung, tên tệp.
5. Đăng xuất và kiểm tra danh sách cùng khung đọc đã trống. Khi ghi hình, giữ App Password ngoài khung hình.
