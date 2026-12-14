using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailSender.Services;

/// <summary>
/// Thông tin cần thiết để gửi một email.
/// </summary>
public sealed class EmailRequest
{
    public required string SmtpHost { get; init; }
    public required int Port { get; init; }
    public required SecureSocketOptions Security { get; init; }

    /// <summary>Địa chỉ Gmail dùng để đăng nhập (đồng thời là địa chỉ người gửi).</summary>
    public required string Username { get; init; }

    /// <summary>App Password 16 ký tự do Google cấp (không phải mật khẩu tài khoản).</summary>
    public required string AppPassword { get; init; }

    public string DisplayName { get; init; } = string.Empty;
    public required IReadOnlyList<MailboxAddress> To { get; init; }
    public IReadOnlyList<MailboxAddress> Cc { get; init; } = [];
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public bool IsHtml { get; init; }
    public IReadOnlyList<string> Attachments { get; init; } = [];
}

/// <summary>
/// Dịch vụ tạo thư MIME (hỗ trợ tiếng Việt UTF-8, tệp đính kèm) và gửi qua SMTP bằng MailKit.
/// </summary>
public static class EmailService
{
    /// <summary>Giới hạn tổng dung lượng tệp đính kèm của Gmail.</summary>
    public const long GmailAttachmentLimit = 25L * 1024 * 1024;

    /// <summary>
    /// Tạo đối tượng MimeMessage từ yêu cầu. Header (tiêu đề, tên người gửi, tên tệp)
    /// và nội dung đều được MimeKit mã hoá UTF-8 nên hiển thị đúng tiếng Việt có dấu.
    /// </summary>
    public static MimeMessage BuildMessage(EmailRequest request)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(request.DisplayName, request.Username));
        message.To.AddRange(request.To);
        message.Cc.AddRange(request.Cc);
        message.Subject = request.Subject;
        message.Date = DateTimeOffset.Now;

        var builder = new BodyBuilder();
        if (request.IsHtml)
        {
            builder.HtmlBody = request.Body;
            builder.TextBody = HtmlToPlainText(request.Body);
        }
        else
        {
            builder.TextBody = request.Body;
        }

        foreach (string path in request.Attachments)
        {
            // MimeKit tự xác định Content-Type theo phần mở rộng, mã hoá Base64
            // và mã hoá tên tệp tiếng Việt theo chuẩn RFC 2231.
            builder.Attachments.Add(path);
        }

        message.Body = builder.ToMessageBody();
        return message;
    }

    /// <summary>
    /// Kết nối SMTP server, xác thực bằng App Password và gửi thư.
    /// Trả về phản hồi cuối cùng của server (mã 250).
    /// </summary>
    public static async Task<string> SendAsync(EmailRequest request, IProtocolLogger? logger,
        CancellationToken cancellationToken = default)
    {
        MimeMessage message = BuildMessage(request);

        using var client = logger is null ? new SmtpClient() : new SmtpClient(logger);
        client.Timeout = 120_000;

        // 1) Kết nối: cổng 587 dùng STARTTLS, cổng 465 dùng SSL/TLS ngay từ đầu.
        await client.ConnectAsync(request.SmtpHost, request.Port, request.Security, cancellationToken);

        // 2) Xác thực: chỉ dùng cơ chế tài khoản/mật khẩu (PLAIN/LOGIN), bỏ OAuth.
        client.AuthenticationMechanisms.Remove("XOAUTH2");
        client.AuthenticationMechanisms.Remove("OAUTHBEARER");
        string password = request.AppPassword.Replace(" ", string.Empty);
        await client.AuthenticateAsync(new NetworkCredential(request.Username, password), cancellationToken);

        // 3) Gửi thư: MAIL FROM -> RCPT TO -> DATA -> nội dung -> "." -> 250 OK.
        string response = await client.SendAsync(message, cancellationToken);

        // 4) Đóng phiên bằng lệnh QUIT.
        await client.DisconnectAsync(true, cancellationToken);
        return response;
    }

    /// <summary>Chuyển HTML đơn giản thành văn bản thuần (phần text/plain dự phòng).</summary>
    private static string HtmlToPlainText(string html)
    {
        string text = System.Text.RegularExpressions.Regex.Replace(html, @"<(br|/p|/div|/h\d|/li)\s*/?>", "\n",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", string.Empty);
        return WebUtility.HtmlDecode(text).Trim();
    }

    /// <summary>Định dạng dung lượng tệp dễ đọc (B, KB, MB).</summary>
    public static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:0.#} KB",
        _ => $"{bytes / (1024.0 * 1024):0.##} MB"
    };
}
