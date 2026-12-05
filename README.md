# SMTP Mail Sender (C# Windows Forms)

Ứng dụng gửi email trực tiếp qua giao thức **SMTP** của Gmail (`smtp.gmail.com`, cổng `587` với mã hóa `STARTTLS`), được xây dựng bằng **C# Windows Forms** trên nền tảng .NET.

---

## Tính năng chính

- **Gửi email qua Gmail SMTP (`587 / STARTTLS`):** Sử dụng thư viện chuẩn `System.Net.Mail` (`SmtpClient` và `MailMessage`) với kết nối bảo mật SSL/TLS.
- **Hỗ trợ tiếng Việt có dấu (UTF-8):** Mã hóa `Encoding.UTF8` cho cả địa chỉ hiển thị, tiêu đề (`Subject`) và nội dung thư (`Body`).
- **Đính kèm tệp tin:** Hỗ trợ chọn tệp đính kèm bất kỳ qua `OpenFileDialog`, xóa tệp đã chọn và giải phóng tài nguyên file sau khi gửi.
- **Hỗ trợ nhiều người nhận:** Cho phép nhập một hoặc nhiều địa chỉ email nhận cách nhau bởi dấu phẩy (`,`) hoặc dấu chấm phẩy (`;`).
- **Giao diện tối giản (Dark Mode) & xử lý bất đồng bộ:** Chạy tiến trình gửi thư trên luồng nền (`Task.Run` / `async-await`) giúp giao diện không bị treo và hiển thị trạng thái theo thời gian thực.

---

## Cấu trúc thư mục

```text
├── FormMain.cs            # Xử lý sự kiện giao diện và logic gửi email qua SMTP
├── FormMain.Designer.cs   # Thiết kế giao diện Windows Forms (Dark Mode)
├── Program.cs             # Điểm khởi chạy chính của ứng dụng
└── README.md              # Tài liệu hướng dẫn dự án
```

---

## Yêu cầu hệ thống

- **Hệ điều hành:** Windows 10 / Windows 11
- **Công cụ phát triển:** Visual Studio 2022 (hoặc .NET SDK hỗ trợ Windows Forms)
- **Tài khoản gửi thư:** Tài khoản Gmail đã bật **Xác minh 2 bước (2-Step Verification)** và tạo **Mật khẩu ứng dụng (App Password 16 ký tự)**.

---

## Hướng dẫn cài đặt và chạy chương trình

1. **Clone repository về máy:**
   ```bash
   git clone https://github.com/Liamz07/ChuongTrinhEmail.git
   ```
2. **Mở dự án:**
   - Mở file giải pháp (`.sln`) hoặc file dự án (`.csproj`) bằng **Visual Studio**.
   - Đảm bảo `Program.cs` khởi chạy `Application.Run(new FormMain());`.
3. **Biên dịch và chạy:**
   - Nhấn `Ctrl + Shift + B` để build project.
   - Nhấn `F5` để khởi chạy ứng dụng.

---

## Hướng dẫn sử dụng

1. **Email gửi (Gmail):** Nhập địa chỉ Gmail của bạn (ví dụ: `example@gmail.com`).
2. **App Password (16 ký tự):** Nhập mật khẩu ứng dụng được tạo trong phần quản lý bảo mật tài khoản Google (có thể tích chọn **Hiện** để kiểm tra ký tự).
3. **Email nhận:** Nhập địa chỉ người nhận (nếu gửi nhiều người, ngăn cách bằng dấu `,` hoặc `;`).
4. **Tiêu đề & Nội dung:** Nhập tiêu đề và nội dung email (hỗ trợ đầy đủ tiếng Việt có dấu).
5. **Tệp đính kèm (tùy chọn):** Bấm **Chọn tệp** để đính kèm file hoặc **Xóa** để gỡ bỏ.
6. Bấm **Gửi email** và theo dõi thông báo trạng thái ở thanh dưới cùng.

---

## Lưu ý bảo mật

- Không sử dụng mật khẩu đăng nhập Gmail thông thường; bắt buộc sử dụng **App Password** khi xác thực qua `smtp.gmail.com:587`.
- Không lưu cứng (hardcode) địa chỉ email cá nhân hoặc App Password vào mã nguồn trước khi đẩy lên GitHub.
