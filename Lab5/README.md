# Lab 5 · Bài 4 · Quản lý phòng vé

Mở Lab5.slnx trong Visual Studio hoặc chạy từ thư mục Lab5 bằng `dotnet run --project QuanLyPhongVe`. Cần Windows, .NET 10 và WebView2 Runtime để xem danh mục.

1. Mở Server, thêm phim với URL ảnh poster HTTPS, giá vé và phòng chiếu. Có thể chọn phim từ danh mục Moveek để điền sẵn poster. Dữ liệu riêng của Lab 5 nằm ở `%LOCALAPPDATA%\Lab5Cinema`.
2. Cho Server lắng nghe rồi mở Client và kết nối đến cùng cổng. Nhân viên chọn client nhận hóa đơn khi đặt hộ.
3. Nhập họ tên, email, chọn phim, phòng và các ghế trong cùng một lần đặt. Xác nhận thanh toán trên Client.
4. Theo dõi hai dòng QR và Biên lai trong nhật ký Server. Sau khi Client hiển thị mã QR, Server gửi thư đầu có ảnh QR nhúng. Sau khi thanh toán mô phỏng thành công, Server gửi biên lai kèm mã hóa đơn, tên khách, phim, phòng, từng ghế, giá, tổng tiền và poster. Một lần đặt nhiều ghế vẫn chỉ có một thư cho mỗi bước. Giữ Server mở đến khi có kết quả gửi.

## Gửi qua SMTP

Trên Server, bấm **Kết nối Gmail** (hoặc **Cấu hình SMTP** nếu đã đặt biến môi trường). Nhân viên nhập Gmail gửi vé và App Password gồm 16 ký tự rồi bấm **Đăng nhập**. Chờ trạng thái **Gmail đã xác thực** trước khi đặt vé. Ứng dụng kiểm tra đăng nhập qua smtp.gmail.com cổng 587 mà không gửi thư thử. Mỗi lần gửi thư sẽ tạo kết nối mới. Tài khoản chỉ dùng trong phiên Server hiện tại. Client nhập địa chỉ người nhận. Nếu chọn xem trước khi khởi động Server, thư chỉ được lưu trên máy và không tự gửi lại khi đăng nhập.

Chọn **Dùng cấu hình mặc định** để quay về các biến môi trường dưới đây. Khi chưa chọn tài khoản và chưa đặt CINEMA_SMTP_HOST, hai bản xem trước có đuôi `-qr.eml` và `-receipt.eml` nằm trong `%LOCALAPPDATA%\Lab5Cinema\Preview`. Dùng dữ liệu giả khi thử.

| Biến | Giá trị |
| --- | --- |
| CINEMA_SMTP_HOST | Tên máy chủ SMTP |
| CINEMA_SMTP_PORT | 587 (STARTTLS, mặc định) hoặc 465 (TLS trực tiếp) |
| CINEMA_SMTP_USER | Địa chỉ email người gửi dùng để đăng nhập |
| CINEMA_SMTP_PASSWORD | Mật khẩu SMTP hoặc mật khẩu ứng dụng |

Gửi thư lỗi không thay đổi trạng thái thanh toán. Nếu gửi QR lỗi, Server vẫn thử gửi biên lai sau khi thanh toán. Kiểm tra nhật ký Server và cấu hình SMTP. Ứng dụng không tự gửi lại.

## Book ticket

Trên Server, bấm **Book ticket** để mở cửa sổ đặt vé và theo dõi hóa đơn. Kết nối Client trước khi gửi hóa đơn. Chọn đúng địa chỉ client, nhập tên và email, chọn phim, phòng, số vé và ghế. Kiểm tra tổng tiền và xác nhận đặt vé.

Chọn một dòng trong nhật ký để xem trạng thái. Cả Server và Client đều hiển thị QR chứa mã hóa đơn và số tiền VND khi chờ thanh toán. Đây là QR mô phỏng, quét mã chỉ hiển thị thông tin. Khách bấm **Xác nhận thanh toán mô phỏng** trên Client để hoàn tất và nhận biên lai. Nếu khách ngắt kết nối trước khi trả tiền, server trả ghế và đánh dấu hóa đơn đã hủy. Nhật ký chỉ hiển thị trong phiên, các dòng đã hủy mất khi đóng cửa sổ.

## Hai nút trên Client

- **Help with booking** chỉ gửi họ tên và email. Trên Server, mở **Book ticket** rồi nhấp đúp dòng **Cần hỗ trợ** để chọn đúng client và điền thông tin. Chưa có ghế nào được giữ ở bước này.
- **Confirm Payment** mở lại hóa đơn chưa trả. Nếu chưa có hóa đơn, nút này tạo yêu cầu đặt vé từ thông tin phim, phòng và ghế đã chọn. Xác nhận trong cửa sổ QR để hoàn tất thanh toán mô phỏng.

## Đặt cùng giá cho nhiều phim

Trong danh sách Film name trên Server, giữ Ctrl để chọn từng phim, Shift để chọn một dãy hoặc nhấn Ctrl+A để chọn tất cả. Nhập giá tại Film ticket price. Nếu có phim chưa được xếp phòng, chọn phòng cho các phim mới. Bấm **Áp dụng giá cho … phim** để lưu. Phim đã có phòng giữ nguyên phòng và poster. Hãy đặt giá trước khi bắt đầu bán vé.
