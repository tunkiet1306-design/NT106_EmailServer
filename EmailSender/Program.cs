namespace EmailSender;

internal static class Program
{
    /// <summary>
    /// Điểm khởi chạy của ứng dụng gửi email qua Gmail SMTP.
    /// Có thể truyền đường dẫn tệp qua tham số dòng lệnh (hoặc kéo thả tệp vào EmailSender.exe)
    /// để đính kèm sẵn các tệp đó.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args));
    }
}
