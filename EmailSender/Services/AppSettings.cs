using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EmailSender.Services;

/// <summary>
/// Lưu thiết lập ứng dụng vào %AppData%\EmailSender\settings.json (nằm ngoài kho Git).
/// Nếu người dùng chọn "Nhớ trên máy này", App Password được mã hoá bằng Windows DPAPI
/// (chỉ tài khoản Windows hiện tại mới giải mã được, không lưu dạng văn bản thuần).
/// </summary>
public sealed class AppSettings
{
    private static readonly byte[] Entropy = "EmailSender-NT106-DPAPI-v1"u8.ToArray();

    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public int SecurityIndex { get; set; }
    public bool RememberAppPassword { get; set; }
    public string EncryptedAppPassword { get; set; } = string.Empty;

    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EmailSender", "settings.json");

    public string GetAppPassword()
    {
        if (string.IsNullOrWhiteSpace(EncryptedAppPassword))
            return string.Empty;
        try
        {
            byte[] encrypted = Convert.FromBase64String(EncryptedAppPassword);
            byte[] plain = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plain);
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    public void SetAppPassword(string? plainPassword, bool remember)
    {
        RememberAppPassword = remember;
        if (!remember || string.IsNullOrWhiteSpace(plainPassword))
        {
            EncryptedAppPassword = string.Empty;
            return;
        }

        byte[] plain = Encoding.UTF8.GetBytes(plainPassword.Replace(" ", string.Empty));
        byte[] encrypted = ProtectedData.Protect(plain, Entropy, DataProtectionScope.CurrentUser);
        EncryptedAppPassword = Convert.ToBase64String(encrypted);
    }

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch (Exception)
        {
            // Tệp cấu hình hỏng thì dùng giá trị mặc định.
        }

        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception)
        {
            // Không lưu được cấu hình không ảnh hưởng chức năng gửi thư.
        }
    }
}
