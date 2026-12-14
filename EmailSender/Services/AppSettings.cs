using System.Text.Json;

namespace EmailSender.Services;

/// <summary>
/// Lưu các thiết lập không nhạy cảm (email, tên hiển thị, máy chủ, cổng) để lần sau mở lại.
/// App Password KHÔNG được lưu xuống đĩa vì lý do bảo mật.
/// </summary>
public sealed class AppSettings
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public int SecurityIndex { get; set; }

    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EmailSender", "settings.json");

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
