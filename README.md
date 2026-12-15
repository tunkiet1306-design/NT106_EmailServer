# Gmail Email Sender – Bài tập Truyền thông với Email Server

Ứng dụng **Windows Forms (.NET 10, C#)** gửi email có dấu tiếng Việt (UTF-8) và tệp đính kèm qua **Gmail SMTP Server**, phục vụ bài tập cá nhân môn **Lập trình mạng căn bản (NT106)** – Trường ĐH Công nghệ Thông tin, ĐHQG-HCM.

## Thông tin sinh viên
- **Sinh viên:** Vũ Tuấn Kiệt – MSSV: `25520966`
- **Lớp:** `NT106.R14.2`
- **Giảng viên hướng dẫn:** ThS. Lê Minh Khánh Hội

## Tính năng chính
- **Gửi email qua Gmail SMTP** bằng thư viện **MailKit / MimeKit** (`SmtpClient` + `MimeMessage`):
  - Hỗ trợ **STARTTLS (cổng 587)** và **SSL/TLS (cổng 465)**.
  - Xác thực an toàn bằng **Google App Password** 16 ký tự (tạo tại `https://myaccount.google.com/apppasswords`).
- **Hỗ trợ đầy đủ tiếng Việt có dấu (UTF-8)**:
  - Tiêu đề thư và tên hiển thị mã hoá chuẩn **RFC 2047** (`=?utf-8?B?...?=`).
  - Nội dung thư hỗ trợ cả **Plain Text (`text/plain; charset=utf-8`)** và **HTML (`multipart/alternative`)**.
- **Đính kèm nhiều tệp (tới 25 MB theo giới hạn Gmail)**:
  - Thêm tệp bằng hộp thoại hoặc kéo thả vào danh sách; tên tệp tiếng Việt mã hoá chuẩn **RFC 2231**, dữ liệu mã hoá **Base64** trong cây `multipart/mixed`.
- **Nhật ký giao tiếp SMTP trực tiếp (`UiProtocolLogger`)**:
  - Ghi rõ từng bước `220` → `EHLO` → `STARTTLS` → `EHLO` → `AUTH` (tự động che mật khẩu bằng `********`) → `MAIL FROM` → `RCPT TO` → `DATA` → `250 OK` → `QUIT`.
  - Hỗ trợ **Xem MIME** (xem trước cấu trúc RFC 5322 / MIME trước khi gửi) và **Lưu log...** ra tệp `.txt`.
- **An toàn thông tin:** App Password **không** được lưu vào mã nguồn hay đẩy lên GitHub. Nếu bật **Nhớ trên máy này**, mật khẩu chỉ được mã hoá cục bộ bằng **Windows DPAPI** (`ProtectedData`) trong `%AppData%\EmailSender\settings.json`.

## Cấu trúc mã nguồn
```
SourceCode/
├── EmailSender.slnx
└── EmailSender/
    ├── EmailSender.csproj
    ├── Program.cs
    ├── MainForm.cs
    ├── MainForm.Designer.cs
    └── Services/
        ├── AppSettings.cs
        ├── EmailService.cs
        └── UiProtocolLogger.cs
```

## Cách biên dịch và chạy
1. Cài đặt **.NET 10 SDK** (trên Windows).
2. Mở terminal tại thư mục `SourceCode/` và chạy:
   ```powershell
   dotnet restore EmailSender.slnx
   dotnet run --project EmailSender\EmailSender.csproj -c Release
   ```
3. Bật Xác minh 2 bước trên tài khoản Google, tạo **App Password** tại https://myaccount.google.com/apppasswords và nhập vào ứng dụng để gửi email.
