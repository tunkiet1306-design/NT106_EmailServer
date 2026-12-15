using System.Diagnostics;
using EmailSender.Services;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailSender;

public partial class MainForm : Form
{
    private const string AppPasswordUrl = "https://myaccount.google.com/apppasswords";
    private readonly AppSettings _settings;
    private CancellationTokenSource? _cts;

    public MainForm() : this([])
    {
    }

    public MainForm(string[] initialAttachments)
    {
        InitializeComponent();

        _settings = AppSettings.Load();
        string envEmail = Environment.GetEnvironmentVariable("GMAIL_USER") ?? string.Empty;
        string envPass = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD") ?? string.Empty;
        txtEmail.Text = string.IsNullOrWhiteSpace(_settings.Email) ? envEmail : _settings.Email;
        string savedPass = _settings.GetAppPassword();
        txtPassword.Text = string.IsNullOrWhiteSpace(envPass) ? savedPass : envPass;
        chkRememberPassword.Checked = _settings.RememberAppPassword || !string.IsNullOrEmpty(savedPass);
        txtDisplayName.Text = _settings.DisplayName;
        txtHost.Text = string.IsNullOrWhiteSpace(_settings.SmtpHost) ? "smtp.gmail.com" : _settings.SmtpHost;
        cboSecurity.SelectedIndex = _settings.SecurityIndex is 0 or 1 ? _settings.SecurityIndex : 0;
        numPort.Value = Math.Clamp(_settings.Port, 1, 65535);

        AddAttachments(initialAttachments);
        UpdateTotalSize();
        ResizeAttachmentColumns();
    }

    // ===================== Tài khoản & máy chủ =====================

    private void cboSecurity_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Gmail: 587 = STARTTLS (nâng cấp kết nối thường lên TLS), 465 = SSL/TLS ngay từ đầu.
        numPort.Value = cboSecurity.SelectedIndex == 1 ? 465 : 587;
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void lnkAppPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(AppPasswordUrl) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Không mở được trình duyệt: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ===================== Tệp đính kèm =====================

    private void btnAddFile_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
            Filter = "Tất cả tệp (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            AddAttachments(dialog.FileNames);
    }

    private void btnRemoveFile_Click(object? sender, EventArgs e) => RemoveSelectedAttachments();

    private void btnClearFiles_Click(object? sender, EventArgs e)
    {
        lvAttachments.Items.Clear();
        UpdateTotalSize();
    }

    private void lvAttachments_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete)
            RemoveSelectedAttachments();
    }

    private void lvAttachments_SizeChanged(object? sender, EventArgs e) => ResizeAttachmentColumns();

    private void ResizeAttachmentColumns()
    {
        int available = lvAttachments.ClientSize.Width - colFileSize.Width - 4;
        if (available > 120)
            colFileName.Width = available;
    }

    private void lvAttachments_DragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private void lvAttachments_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files)
            AddAttachments(files);
    }

    private void AddAttachments(IEnumerable<string> paths)
    {
        foreach (string path in paths)
        {
            if (!File.Exists(path))
                continue;

            string fullPath = Path.GetFullPath(path);
            bool exists = lvAttachments.Items.Cast<ListViewItem>()
                .Any(i => string.Equals((string)i.Tag!, fullPath, StringComparison.OrdinalIgnoreCase));
            if (exists)
                continue;

            var info = new FileInfo(fullPath);
            var item = new ListViewItem(info.Name) { Tag = fullPath, ToolTipText = fullPath };
            item.SubItems.Add(EmailService.FormatSize(info.Length));
            lvAttachments.Items.Add(item);
        }

        UpdateTotalSize();
    }

    private void RemoveSelectedAttachments()
    {
        foreach (ListViewItem item in lvAttachments.SelectedItems.Cast<ListViewItem>().ToList())
            lvAttachments.Items.Remove(item);
        UpdateTotalSize();
    }

    private long GetTotalAttachmentSize() => lvAttachments.Items.Cast<ListViewItem>()
        .Select(i => (string)i.Tag!)
        .Where(File.Exists)
        .Sum(p => new FileInfo(p).Length);

    private void UpdateTotalSize()
    {
        int count = lvAttachments.Items.Count;
        if (count == 0)
        {
            lblTotalSize.Text = "Chưa có tệp đính kèm (giới hạn Gmail: 25 MB)";
            lblTotalSize.ForeColor = SystemColors.ControlText;
            return;
        }

        long total = GetTotalAttachmentSize();
        lblTotalSize.Text = $"{count} tệp – tổng {EmailService.FormatSize(total)} / 25 MB";
        lblTotalSize.ForeColor = total > EmailService.GmailAttachmentLimit ? Color.Red : Color.DarkGreen;
    }

    // ===================== Soạn thư =====================

    private void btnSample_Click(object? sender, EventArgs e)
    {
        txtSubject.Text = "Bài tập Email Server – Thư thử nghiệm tiếng Việt có tệp đính kèm";
        txtBody.Text =
            "Kính gửi Thầy/Cô,\r\n\r\n" +
            "Đây là email được gửi từ chương trình \"Gửi Email qua Gmail SMTP\" viết bằng C# (WinForms + MailKit) " +
            "cho bài tập Truyền thông với Email Server – môn Lập trình mạng căn bản.\r\n\r\n" +
            "Nội dung thư dùng tiếng Việt có dấu đầy đủ: Trường Đại học Công nghệ Thông tin – ĐHQG TP.HCM, " +
            "Khoa Mạng máy tính và Truyền thông. Chữ cái đặc biệt: ă â đ ê ô ơ ư – Ă Â Đ Ê Ô Ơ Ư; " +
            "dấu thanh: à á ả ã ạ, ề ế ể ễ ệ, ồ ố ổ ỗ ộ, ừ ứ ử ữ ự, ỳ ý ỷ ỹ ỵ.\r\n\r\n" +
            "Thư có kèm theo tệp đính kèm để kiểm tra chức năng gửi tệp.\r\n\r\n" +
            "Trân trọng,\r\n" +
            (string.IsNullOrWhiteSpace(txtDisplayName.Text) ? "Sinh viên" : txtDisplayName.Text.Trim());
        chkHtml.Checked = false;
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        txtTo.Clear();
        txtCc.Clear();
        txtSubject.Clear();
        txtBody.Clear();
        chkHtml.Checked = false;
        lvAttachments.Items.Clear();
        UpdateTotalSize();
        txtLog.Clear();
        SetStatus("Sẵn sàng");
        txtTo.Focus();
    }

    private void btnPreviewMime_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSubject.Text) && string.IsNullOrWhiteSpace(txtBody.Text) && lvAttachments.Items.Count == 0)
        {
            MessageBox.Show(this, "Hãy nhập tiêu đề, nội dung hoặc chọn tệp đính kèm trước khi xem cấu trúc MIME.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string senderEmail = MailboxAddress.TryParse(txtEmail.Text.Trim(), out _) && txtEmail.Text.Contains('@')
            ? txtEmail.Text.Trim()
            : "sinhvien@gmail.com";
        if (!TryParseAddresses(txtTo.Text, out List<MailboxAddress> to, out _) || to.Count == 0)
            to = [MailboxAddress.Parse("nguoinhan@gmail.com")];
        TryParseAddresses(txtCc.Text, out List<MailboxAddress> cc, out _);

        var previewRequest = new EmailRequest
        {
            SmtpHost = txtHost.Text.Trim(),
            Port = (int)numPort.Value,
            Security = cboSecurity.SelectedIndex == 1 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
            Username = senderEmail,
            AppPassword = string.Empty,
            DisplayName = txtDisplayName.Text.Trim(),
            To = to,
            Cc = cc,
            Subject = string.IsNullOrWhiteSpace(txtSubject.Text) ? "(Chưa có tiêu đề)" : txtSubject.Text.Trim(),
            Body = txtBody.Text,
            IsHtml = chkHtml.Checked,
            Attachments = lvAttachments.Items.Cast<ListViewItem>().Select(i => (string)i.Tag!).Where(File.Exists).ToList()
        };

        MimeMessage message = EmailService.BuildMessage(previewRequest);
        using var ms = new MemoryStream();
        message.WriteTo(ms);
        string rawMime = System.Text.Encoding.UTF8.GetString(ms.ToArray());
        string displayMime = TrimLongBase64Lines(rawMime);

        using var dlg = new Form
        {
            Text = "Xem trước thông điệp MIME (RFC 5322 / RFC 2047 / RFC 2231)",
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(840, 580),
            MinimumSize = new Size(640, 420)
        };
        var box = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false,
            Font = new Font("Consolas", 9.5F),
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.FromArgb(220, 220, 220),
            Text = displayMime
        };
        dlg.Controls.Add(box);
        dlg.Shown += (_, _) => box.Select(0, 0);
        dlg.ShowDialog(this);
    }

    private static string TrimLongBase64Lines(string rawMime)
    {
        var lines = rawMime.Split(["\r\n", "\n"], StringSplitOptions.None);
        var sb = new System.Text.StringBuilder();
        int base64Run = 0;
        bool inAttachment = false;
        foreach (string line in lines)
        {
            if (line.StartsWith("Content-Disposition: attachment", StringComparison.OrdinalIgnoreCase))
                inAttachment = true;
            else if (line.StartsWith("--", StringComparison.Ordinal))
            {
                inAttachment = false;
                base64Run = 0;
            }

            if (inAttachment && line.Length >= 60 && !line.Contains(':') && !line.Contains(';'))
            {
                base64Run++;
                if (base64Run <= 4)
                    sb.AppendLine(line);
                else if (base64Run == 5)
                    sb.AppendLine("... [nội dung Base64 của tệp đính kèm được rút gọn khi xem trước] ...");
                continue;
            }

            base64Run = 0;
            sb.AppendLine(line);
        }
        return sb.ToString();
    }

    private void btnSaveLog_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLog.Text))
        {
            MessageBox.Show(this, "Chưa có nhật ký SMTP để lưu.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Lưu nhật ký giao tiếp SMTP",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = $"smtp_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(dialog.FileName, txtLog.Text, System.Text.Encoding.UTF8);
            SetStatus("Đã lưu nhật ký tới " + dialog.FileName);
        }
    }

    // ===================== Gửi thư =====================

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRequest(out EmailRequest? request) || request is null)
            return;

        _cts = new CancellationTokenSource();
        SetBusy(true);
        txtLog.Clear();
        AppendLog($"=== {DateTime.Now:dd/MM/yyyy HH:mm:ss} – Bắt đầu gửi email tới {string.Join(", ", request.To)} ===");

        try
        {
            using var logger = new UiProtocolLogger(AppendLog);
            string response = await Task.Run(() => EmailService.SendAsync(request, logger, _cts.Token));

            AppendLog("=== Gửi email THÀNH CÔNG. Phản hồi cuối cùng của server: 250 " + response + " ===");
            SetStatus($"Đã gửi thành công lúc {DateTime.Now:HH:mm:ss} tới {request.To.Count + request.Cc.Count} người nhận");
            SaveSettings();

            MessageBox.Show(this,
                $"Gửi email thành công!\n\nNgười nhận: {string.Join(", ", request.To.Select(a => a.Address))}" +
                $"\nTệp đính kèm: {request.Attachments.Count}\n\nServer: 250 {response}",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (AuthenticationException ex)
        {
            ReportError("Xác thực thất bại. Hãy kiểm tra địa chỉ Gmail và App Password " +
                        "(phải bật Xác minh 2 bước và tạo App Password, không dùng mật khẩu Google thông thường).", ex);
        }
        catch (SmtpCommandException ex)
        {
            ReportError($"Server từ chối lệnh SMTP (mã {(int)ex.StatusCode}): {ex.Message}", ex);
        }
        catch (SmtpProtocolException ex)
        {
            ReportError("Lỗi giao thức SMTP: " + ex.Message, ex);
        }
        catch (OperationCanceledException ex)
        {
            ReportError("Đã huỷ thao tác gửi email.", ex);
        }
        catch (Exception ex) when (ex is System.Net.Sockets.SocketException or IOException or TimeoutException)
        {
            ReportError("Không kết nối được tới máy chủ SMTP. Kiểm tra mạng, tên máy chủ và cổng.", ex);
        }
        catch (Exception ex)
        {
            ReportError("Đã xảy ra lỗi: " + ex.Message, ex);
        }
        finally
        {
            SetBusy(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    /// <summary>Kiểm tra dữ liệu nhập và tạo yêu cầu gửi thư.</summary>
    private bool TryBuildRequest(out EmailRequest? request)
    {
        request = null;
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text.Replace(" ", string.Empty);

        if (!IsValidEmailAddress(email))
            return Invalid("Vui lòng nhập địa chỉ Gmail hợp lệ để đăng nhập.", txtEmail);
        if (password.Length == 0)
            return Invalid("Vui lòng nhập App Password (16 ký tự) của tài khoản Gmail.", txtPassword);
        if (string.IsNullOrWhiteSpace(txtHost.Text))
            return Invalid("Vui lòng nhập máy chủ SMTP.", txtHost);

        if (!TryParseAddresses(txtTo.Text, out List<MailboxAddress> to, out string? badTo) || to.Count == 0)
            return Invalid(badTo is null ? "Vui lòng nhập ít nhất một địa chỉ người nhận." : $"Địa chỉ người nhận không hợp lệ: {badTo}", txtTo);
        if (!TryParseAddresses(txtCc.Text, out List<MailboxAddress> cc, out string? badCc))
            return Invalid($"Địa chỉ CC không hợp lệ: {badCc}", txtCc);
        if (string.IsNullOrWhiteSpace(txtSubject.Text))
            return Invalid("Vui lòng nhập tiêu đề thư.", txtSubject);
        if (string.IsNullOrWhiteSpace(txtBody.Text))
            return Invalid("Vui lòng nhập nội dung thư.", txtBody);

        List<string> attachments = lvAttachments.Items.Cast<ListViewItem>().Select(i => (string)i.Tag!).ToList();
        string? missing = attachments.FirstOrDefault(p => !File.Exists(p));
        if (missing is not null)
            return Invalid($"Không tìm thấy tệp đính kèm: {missing}", lvAttachments);
        if (GetTotalAttachmentSize() > EmailService.GmailAttachmentLimit)
            return Invalid("Tổng dung lượng tệp đính kèm vượt quá 25 MB (giới hạn của Gmail).", lvAttachments);

        request = new EmailRequest
        {
            SmtpHost = txtHost.Text.Trim(),
            Port = (int)numPort.Value,
            Security = cboSecurity.SelectedIndex == 1 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
            Username = email,
            AppPassword = password,
            DisplayName = txtDisplayName.Text.Trim(),
            To = to,
            Cc = cc,
            Subject = txtSubject.Text.Trim(),
            Body = txtBody.Text,
            IsHtml = chkHtml.Checked,
            Attachments = attachments
        };
        return true;
    }

    private static bool IsValidEmailAddress(string text)
    {
        if (!MailboxAddress.TryParse(text, out MailboxAddress? parsed))
            return false;
        int at = parsed.Address.IndexOf('@');
        if (at <= 0 || at == parsed.Address.Length - 1)
            return false;
        string domain = parsed.Address[(at + 1)..];
        return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
    }

    private static bool TryParseAddresses(string text, out List<MailboxAddress> result, out string? invalid)
    {
        result = [];
        invalid = null;
        foreach (string part in text.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!MailboxAddress.TryParse(part, out MailboxAddress? address) || !IsValidEmailAddress(address.Address))
            {
                invalid = part;
                return false;
            }
            result.Add(address);
        }
        return true;
    }

    private bool Invalid(string message, Control focus)
    {
        MessageBox.Show(this, message, "Thiếu hoặc sai thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        return false;
    }

    private void ReportError(string message, Exception ex)
    {
        AppendLog("!!! LỖI: " + ex.GetType().Name + " – " + ex.Message);
        SetStatus("Gửi thất bại");
        MessageBox.Show(this, message, "Gửi email thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // ===================== Tiện ích giao diện =====================

    private void AppendLog(string line)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => AppendLog(line));
            return;
        }

        txtLog.AppendText(line + Environment.NewLine);
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void SetBusy(bool busy)
    {
        btnSend.Enabled = !busy;
        btnNew.Enabled = !busy;
        btnSample.Enabled = !busy;
        btnPreviewMime.Enabled = !busy;
        btnSaveLog.Enabled = !busy;
        grpAccount.Enabled = !busy;
        grpAttach.Enabled = !busy;
        tlpCompose.Enabled = !busy;
        progressBar.Visible = busy;
        UseWaitCursor = busy;
        btnSend.Text = busy ? "Đang gửi..." : "✉ Gửi email";
        if (busy)
            SetStatus("Đang kết nối và gửi email...");
    }

    private void SaveSettings()
    {
        _settings.Email = txtEmail.Text.Trim();
        _settings.DisplayName = txtDisplayName.Text.Trim();
        _settings.SmtpHost = txtHost.Text.Trim();
        _settings.Port = (int)numPort.Value;
        _settings.SecurityIndex = cboSecurity.SelectedIndex;
        _settings.SetAppPassword(txtPassword.Text, chkRememberPassword.Checked);
        _settings.Save();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _cts?.Cancel();
        SaveSettings();
    }
}
