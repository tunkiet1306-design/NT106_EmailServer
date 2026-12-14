using System.Text;
using MailKit;

namespace EmailSender.Services;

/// <summary>
/// Bộ ghi log giao thức SMTP hiển thị lên giao diện.
/// - Dòng client gửi được đánh dấu "C:", dòng server trả về đánh dấu "S:".
/// - Thông tin xác thực (AUTH) được che bằng "********".
/// - Phần nội dung thư sau lệnh DATA (có thể rất lớn do tệp đính kèm Base64)
///   được tóm tắt bằng số byte thay vì in toàn bộ.
/// </summary>
public sealed class UiProtocolLogger(Action<string> write) : IProtocolLogger
{
    private const string Mask = "********";
    private bool _inData;
    private long _dataBytes;

    public IAuthenticationSecretDetector? AuthenticationSecretDetector { get; set; }

    public void LogConnect(Uri uri) => write($"*** Đang kết nối tới {uri.Host}:{uri.Port} ...");

    public void LogClient(byte[] buffer, int offset, int count)
    {
        if (_inData)
        {
            _dataBytes += count;
            return;
        }

        WriteLines("C: ", RedactSecrets(buffer, offset, count));
    }

    public void LogServer(byte[] buffer, int offset, int count)
    {
        if (_inData)
        {
            write($"C: [Nội dung thư MIME (header + thân thư + tệp đính kèm): {_dataBytes:N0} bytes, kết thúc bằng <CRLF>.<CRLF>]");
            _inData = false;
        }

        string text = Encoding.UTF8.GetString(buffer, offset, count);
        foreach (string line in SplitLines(text))
        {
            write("S: " + line);
            if (line.StartsWith("354", StringComparison.Ordinal))
            {
                _inData = true;
                _dataBytes = 0;
            }
        }
    }

    public void Dispose()
    {
    }

    private string RedactSecrets(byte[] buffer, int offset, int count)
    {
        IList<AuthenticationSecret>? secrets = AuthenticationSecretDetector?.DetectSecrets(buffer, offset, count);
        if (secrets is null || secrets.Count == 0)
            return Encoding.UTF8.GetString(buffer, offset, count);

        var sb = new StringBuilder();
        int index = offset;
        foreach (AuthenticationSecret secret in secrets)
        {
            sb.Append(Encoding.UTF8.GetString(buffer, index, secret.StartIndex - index));
            sb.Append(Mask);
            index = secret.StartIndex + secret.Length;
        }

        int end = offset + count;
        if (index < end)
            sb.Append(Encoding.UTF8.GetString(buffer, index, end - index));
        return sb.ToString();
    }

    private void WriteLines(string prefix, string text)
    {
        foreach (string line in SplitLines(text))
            write(prefix + line);
    }

    private static IEnumerable<string> SplitLines(string text) =>
        text.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
}
