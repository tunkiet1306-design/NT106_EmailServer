namespace EmailSender
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tlpRoot = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            grpAccount = new GroupBox();
            tlpAccount = new TableLayoutPanel();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            flpPasswordOpts = new FlowLayoutPanel();
            chkShowPassword = new CheckBox();
            chkRememberPassword = new CheckBox();
            lblDisplayName = new Label();
            txtDisplayName = new TextBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            numPort = new NumericUpDown();
            lblSecurity = new Label();
            cboSecurity = new ComboBox();
            lnkAppPassword = new LinkLabel();
            grpAttach = new GroupBox();
            tlpAttach = new TableLayoutPanel();
            lvAttachments = new ListView();
            colFileName = new ColumnHeader();
            colFileSize = new ColumnHeader();
            flpAttachButtons = new FlowLayoutPanel();
            btnAddFile = new Button();
            btnRemoveFile = new Button();
            btnClearFiles = new Button();
            lblTotalSize = new Label();
            tlpRight = new TableLayoutPanel();
            grpCompose = new GroupBox();
            tlpCompose = new TableLayoutPanel();
            lblTo = new Label();
            txtTo = new TextBox();
            lblCc = new Label();
            txtCc = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            chkHtml = new CheckBox();
            txtBody = new TextBox();
            flpButtons = new FlowLayoutPanel();
            btnSend = new Button();
            btnNew = new Button();
            btnSample = new Button();
            btnPreviewMime = new Button();
            btnSaveLog = new Button();
            grpLog = new GroupBox();
            txtLog = new TextBox();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            progressBar = new ToolStripProgressBar();
            tlpRoot.SuspendLayout();
            tlpLeft.SuspendLayout();
            grpAccount.SuspendLayout();
            tlpAccount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            grpAttach.SuspendLayout();
            tlpAttach.SuspendLayout();
            flpAttachButtons.SuspendLayout();
            flpPasswordOpts.SuspendLayout();
            tlpRight.SuspendLayout();
            grpCompose.SuspendLayout();
            tlpCompose.SuspendLayout();
            flpButtons.SuspendLayout();
            grpLog.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpRoot.Controls.Add(tlpLeft, 0, 0);
            tlpRoot.Controls.Add(tlpRight, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(6);
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1180, 746);
            tlpRoot.TabIndex = 0;
            // 
            // tlpLeft
            // 
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(grpAccount, 0, 0);
            tlpLeft.Controls.Add(grpAttach, 0, 1);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Margin = new Padding(0);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.TabIndex = 0;
            // 
            // grpAccount
            // 
            grpAccount.Controls.Add(tlpAccount);
            grpAccount.Dock = DockStyle.Fill;
            grpAccount.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpAccount.Name = "grpAccount";
            grpAccount.Padding = new Padding(8);
            grpAccount.TabIndex = 0;
            grpAccount.TabStop = false;
            grpAccount.Text = "Tài khoản Gmail (SMTP)";
            // 
            // tlpAccount
            // 
            tlpAccount.ColumnCount = 2;
            tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAccount.Controls.Add(lblEmail, 0, 0);
            tlpAccount.Controls.Add(txtEmail, 1, 0);
            tlpAccount.Controls.Add(lblPassword, 0, 1);
            tlpAccount.Controls.Add(txtPassword, 1, 1);
            tlpAccount.Controls.Add(flpPasswordOpts, 1, 2);
            tlpAccount.Controls.Add(lblDisplayName, 0, 3);
            tlpAccount.Controls.Add(txtDisplayName, 1, 3);
            tlpAccount.Controls.Add(lblHost, 0, 4);
            tlpAccount.Controls.Add(txtHost, 1, 4);
            tlpAccount.Controls.Add(lblPort, 0, 5);
            tlpAccount.Controls.Add(numPort, 1, 5);
            tlpAccount.Controls.Add(lblSecurity, 0, 6);
            tlpAccount.Controls.Add(cboSecurity, 1, 6);
            tlpAccount.Controls.Add(lnkAppPassword, 0, 7);
            tlpAccount.SetColumnSpan(lnkAppPassword, 2);
            tlpAccount.Dock = DockStyle.Fill;
            tlpAccount.Font = new Font("Segoe UI", 9.75F);
            tlpAccount.Name = "tlpAccount";
            tlpAccount.RowCount = 9;
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpAccount.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAccount.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email Gmail:";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "tenban@gmail.com";
            txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "App Password:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "16 ký tự do Google cấp";
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // flpPasswordOpts
            // 
            flpPasswordOpts.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpPasswordOpts.AutoSize = true;
            flpPasswordOpts.Controls.Add(chkShowPassword);
            flpPasswordOpts.Controls.Add(chkRememberPassword);
            flpPasswordOpts.Margin = new Padding(0);
            flpPasswordOpts.Name = "flpPasswordOpts";
            flpPasswordOpts.TabIndex = 2;
            flpPasswordOpts.WrapContents = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Margin = new Padding(3, 3, 10, 3);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.TabIndex = 0;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkRememberPassword
            // 
            chkRememberPassword.AutoSize = true;
            chkRememberPassword.Margin = new Padding(3);
            chkRememberPassword.Name = "chkRememberPassword";
            chkRememberPassword.TabIndex = 1;
            chkRememberPassword.Text = "Nhớ trên máy này";
            chkRememberPassword.UseVisualStyleBackColor = true;
            // 
            // lblDisplayName
            // 
            lblDisplayName.Anchor = AnchorStyles.Left;
            lblDisplayName.AutoSize = true;
            lblDisplayName.Name = "lblDisplayName";
            lblDisplayName.Text = "Tên hiển thị:";
            // 
            // txtDisplayName
            // 
            txtDisplayName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDisplayName.Name = "txtDisplayName";
            txtDisplayName.PlaceholderText = "Ví dụ: Vũ Tuấn Kiệt";
            txtDisplayName.TabIndex = 3;
            // 
            // lblHost
            // 
            lblHost.Anchor = AnchorStyles.Left;
            lblHost.AutoSize = true;
            lblHost.Name = "lblHost";
            lblHost.Text = "Máy chủ SMTP:";
            // 
            // txtHost
            // 
            txtHost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtHost.Name = "txtHost";
            txtHost.TabIndex = 4;
            txtHost.Text = "smtp.gmail.com";
            // 
            // lblPort
            // 
            lblPort.Anchor = AnchorStyles.Left;
            lblPort.AutoSize = true;
            lblPort.Name = "lblPort";
            lblPort.Text = "Cổng (Port):";
            // 
            // numPort
            // 
            numPort.Anchor = AnchorStyles.Left;
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(100, 25);
            numPort.TabIndex = 5;
            numPort.Value = new decimal(new int[] { 587, 0, 0, 0 });
            // 
            // lblSecurity
            // 
            lblSecurity.Anchor = AnchorStyles.Left;
            lblSecurity.AutoSize = true;
            lblSecurity.Name = "lblSecurity";
            lblSecurity.Text = "Bảo mật:";
            // 
            // cboSecurity
            // 
            cboSecurity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboSecurity.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSecurity.Items.AddRange(new object[] { "STARTTLS (cổng 587)", "SSL/TLS (cổng 465)" });
            cboSecurity.Name = "cboSecurity";
            cboSecurity.TabIndex = 6;
            cboSecurity.SelectedIndexChanged += cboSecurity_SelectedIndexChanged;
            // 
            // lnkAppPassword
            // 
            lnkAppPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lnkAppPassword.AutoSize = true;
            lnkAppPassword.Name = "lnkAppPassword";
            lnkAppPassword.TabIndex = 7;
            lnkAppPassword.TabStop = true;
            lnkAppPassword.Text = "Chưa có App Password? Tạo tại myaccount.google.com/apppasswords";
            lnkAppPassword.LinkClicked += lnkAppPassword_LinkClicked;
            // 
            // grpAttach
            // 
            grpAttach.Controls.Add(tlpAttach);
            grpAttach.Dock = DockStyle.Fill;
            grpAttach.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpAttach.Name = "grpAttach";
            grpAttach.Padding = new Padding(8);
            grpAttach.TabIndex = 1;
            grpAttach.TabStop = false;
            grpAttach.Text = "Tệp đính kèm (kéo thả tệp vào danh sách)";
            // 
            // tlpAttach
            // 
            tlpAttach.ColumnCount = 1;
            tlpAttach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAttach.Controls.Add(lvAttachments, 0, 0);
            tlpAttach.Controls.Add(flpAttachButtons, 0, 1);
            tlpAttach.Controls.Add(lblTotalSize, 0, 2);
            tlpAttach.Dock = DockStyle.Fill;
            tlpAttach.Font = new Font("Segoe UI", 9.75F);
            tlpAttach.Name = "tlpAttach";
            tlpAttach.RowCount = 3;
            tlpAttach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAttach.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpAttach.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpAttach.TabIndex = 0;
            // 
            // lvAttachments
            // 
            lvAttachments.AllowDrop = true;
            lvAttachments.Columns.AddRange(new ColumnHeader[] { colFileName, colFileSize });
            lvAttachments.Dock = DockStyle.Fill;
            lvAttachments.FullRowSelect = true;
            lvAttachments.GridLines = true;
            lvAttachments.Name = "lvAttachments";
            lvAttachments.TabIndex = 0;
            lvAttachments.UseCompatibleStateImageBehavior = false;
            lvAttachments.View = View.Details;
            lvAttachments.DragDrop += lvAttachments_DragDrop;
            lvAttachments.DragEnter += lvAttachments_DragEnter;
            lvAttachments.KeyDown += lvAttachments_KeyDown;
            lvAttachments.SizeChanged += lvAttachments_SizeChanged;
            // 
            // colFileName
            // 
            colFileName.Text = "Tên tệp";
            colFileName.Width = 310;
            // 
            // colFileSize
            // 
            colFileSize.Text = "Kích thước";
            colFileSize.TextAlign = HorizontalAlignment.Right;
            colFileSize.Width = 105;
            // 
            // flpAttachButtons
            // 
            flpAttachButtons.Controls.Add(btnAddFile);
            flpAttachButtons.Controls.Add(btnRemoveFile);
            flpAttachButtons.Controls.Add(btnClearFiles);
            flpAttachButtons.Dock = DockStyle.Fill;
            flpAttachButtons.Name = "flpAttachButtons";
            flpAttachButtons.TabIndex = 1;
            // 
            // btnAddFile
            // 
            btnAddFile.Name = "btnAddFile";
            btnAddFile.Size = new Size(120, 34);
            btnAddFile.TabIndex = 0;
            btnAddFile.Text = "📎 Thêm tệp...";
            btnAddFile.UseVisualStyleBackColor = true;
            btnAddFile.Click += btnAddFile_Click;
            // 
            // btnRemoveFile
            // 
            btnRemoveFile.Name = "btnRemoveFile";
            btnRemoveFile.Size = new Size(100, 34);
            btnRemoveFile.TabIndex = 1;
            btnRemoveFile.Text = "Xoá tệp";
            btnRemoveFile.UseVisualStyleBackColor = true;
            btnRemoveFile.Click += btnRemoveFile_Click;
            // 
            // btnClearFiles
            // 
            btnClearFiles.Name = "btnClearFiles";
            btnClearFiles.Size = new Size(100, 34);
            btnClearFiles.TabIndex = 2;
            btnClearFiles.Text = "Xoá tất cả";
            btnClearFiles.UseVisualStyleBackColor = true;
            btnClearFiles.Click += btnClearFiles_Click;
            // 
            // lblTotalSize
            // 
            lblTotalSize.Anchor = AnchorStyles.Left;
            lblTotalSize.AutoSize = true;
            lblTotalSize.Name = "lblTotalSize";
            lblTotalSize.Text = "Chưa có tệp đính kèm (giới hạn Gmail: 25 MB)";
            // 
            // tlpRight
            // 
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(grpCompose, 0, 0);
            tlpRight.Controls.Add(flpButtons, 0, 1);
            tlpRight.Controls.Add(grpLog, 0, 2);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Margin = new Padding(0);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 3;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpRight.TabIndex = 1;
            // 
            // grpCompose
            // 
            grpCompose.Controls.Add(tlpCompose);
            grpCompose.Dock = DockStyle.Fill;
            grpCompose.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpCompose.Name = "grpCompose";
            grpCompose.Padding = new Padding(8);
            grpCompose.TabIndex = 0;
            grpCompose.TabStop = false;
            grpCompose.Text = "Soạn thư";
            // 
            // tlpCompose
            // 
            tlpCompose.ColumnCount = 2;
            tlpCompose.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpCompose.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCompose.Controls.Add(lblTo, 0, 0);
            tlpCompose.Controls.Add(txtTo, 1, 0);
            tlpCompose.Controls.Add(lblCc, 0, 1);
            tlpCompose.Controls.Add(txtCc, 1, 1);
            tlpCompose.Controls.Add(lblSubject, 0, 2);
            tlpCompose.Controls.Add(txtSubject, 1, 2);
            tlpCompose.Controls.Add(lblBody, 0, 3);
            tlpCompose.Controls.Add(chkHtml, 1, 3);
            tlpCompose.Controls.Add(txtBody, 0, 4);
            tlpCompose.SetColumnSpan(txtBody, 2);
            tlpCompose.Dock = DockStyle.Fill;
            tlpCompose.Font = new Font("Segoe UI", 9.75F);
            tlpCompose.Name = "tlpCompose";
            tlpCompose.RowCount = 5;
            tlpCompose.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCompose.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCompose.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCompose.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpCompose.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCompose.TabIndex = 0;
            // 
            // lblTo
            // 
            lblTo.Anchor = AnchorStyles.Left;
            lblTo.AutoSize = true;
            lblTo.Name = "lblTo";
            lblTo.Text = "Đến (To):";
            // 
            // txtTo
            // 
            txtTo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Name = "txtTo";
            txtTo.PlaceholderText = "nguoinhan@gmail.com (nhiều địa chỉ cách nhau bằng dấu phẩy hoặc chấm phẩy)";
            txtTo.TabIndex = 0;
            // 
            // lblCc
            // 
            lblCc.Anchor = AnchorStyles.Left;
            lblCc.AutoSize = true;
            lblCc.Name = "lblCc";
            lblCc.Text = "CC:";
            // 
            // txtCc
            // 
            txtCc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCc.Name = "txtCc";
            txtCc.PlaceholderText = "(không bắt buộc)";
            txtCc.TabIndex = 1;
            // 
            // lblSubject
            // 
            lblSubject.Anchor = AnchorStyles.Left;
            lblSubject.AutoSize = true;
            lblSubject.Name = "lblSubject";
            lblSubject.Text = "Tiêu đề:";
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Name = "txtSubject";
            txtSubject.TabIndex = 2;
            // 
            // lblBody
            // 
            lblBody.Anchor = AnchorStyles.Left;
            lblBody.AutoSize = true;
            lblBody.Name = "lblBody";
            lblBody.Text = "Nội dung:";
            // 
            // chkHtml
            // 
            chkHtml.Anchor = AnchorStyles.Left;
            chkHtml.AutoSize = true;
            chkHtml.Name = "chkHtml";
            chkHtml.TabIndex = 3;
            chkHtml.Text = "Gửi nội dung dạng HTML";
            chkHtml.UseVisualStyleBackColor = true;
            // 
            // txtBody
            // 
            txtBody.AcceptsReturn = true;
            txtBody.AcceptsTab = true;
            txtBody.Dock = DockStyle.Fill;
            txtBody.Font = new Font("Segoe UI", 10.5F);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.TabIndex = 4;
            // 
            // flpButtons
            // 
            flpButtons.Controls.Add(btnSend);
            flpButtons.Controls.Add(btnNew);
            flpButtons.Controls.Add(btnSample);
            flpButtons.Controls.Add(btnPreviewMime);
            flpButtons.Controls.Add(btnSaveLog);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(0, 4, 4, 0);
            flpButtons.TabIndex = 1;
            flpButtons.WrapContents = false;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(26, 115, 232);
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(140, 40);
            btnSend.TabIndex = 0;
            btnSend.Text = "✉ Gửi email";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 9.75F);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(110, 40);
            btnNew.TabIndex = 1;
            btnNew.Text = "Soạn thư mới";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSample
            // 
            btnSample.Font = new Font("Segoe UI", 9.75F);
            btnSample.Name = "btnSample";
            btnSample.Size = new Size(155, 40);
            btnSample.TabIndex = 2;
            btnSample.Text = "Điền thư mẫu tiếng Việt";
            btnSample.UseVisualStyleBackColor = true;
            btnSample.Click += btnSample_Click;
            // 
            // btnPreviewMime
            // 
            btnPreviewMime.Font = new Font("Segoe UI", 9.75F);
            btnPreviewMime.Name = "btnPreviewMime";
            btnPreviewMime.Size = new Size(100, 40);
            btnPreviewMime.TabIndex = 3;
            btnPreviewMime.Text = "Xem MIME";
            btnPreviewMime.UseVisualStyleBackColor = true;
            btnPreviewMime.Click += btnPreviewMime_Click;
            // 
            // btnSaveLog
            // 
            btnSaveLog.Font = new Font("Segoe UI", 9.75F);
            btnSaveLog.Name = "btnSaveLog";
            btnSaveLog.Size = new Size(92, 40);
            btnSaveLog.TabIndex = 4;
            btnSaveLog.Text = "Lưu log...";
            btnSaveLog.UseVisualStyleBackColor = true;
            btnSaveLog.Click += btnSaveLog_Click;
            // 
            // grpLog
            // 
            grpLog.Controls.Add(txtLog);
            grpLog.Dock = DockStyle.Fill;
            grpLog.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpLog.Name = "grpLog";
            grpLog.Padding = new Padding(8);
            grpLog.TabIndex = 2;
            grpLog.TabStop = false;
            grpLog.Text = "Nhật ký giao tiếp SMTP (C: client gửi, S: server trả lời)";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(30, 30, 30);
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.FromArgb(220, 220, 220);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.TabIndex = 0;
            txtLog.WordWrap = false;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar });
            statusStrip.Name = "statusStrip";
            statusStrip.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Spring = true;
            lblStatus.Text = "Sẵn sàng";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            progressBar.MarqueeAnimationSpeed = 30;
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(160, 16);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 860);
            Controls.Add(tlpRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1120, 720);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gửi Email qua Gmail SMTP – Vũ Tuấn Kiệt (25520966)";
            FormClosing += MainForm_FormClosing;
            tlpRoot.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            grpAccount.ResumeLayout(false);
            tlpAccount.ResumeLayout(false);
            tlpAccount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            grpAttach.ResumeLayout(false);
            tlpAttach.ResumeLayout(false);
            tlpAttach.PerformLayout();
            flpAttachButtons.ResumeLayout(false);
            flpPasswordOpts.ResumeLayout(false);
            flpPasswordOpts.PerformLayout();
            tlpRight.ResumeLayout(false);
            grpCompose.ResumeLayout(false);
            tlpCompose.ResumeLayout(false);
            tlpCompose.PerformLayout();
            flpButtons.ResumeLayout(false);
            grpLog.ResumeLayout(false);
            grpLog.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpRoot;
        private TableLayoutPanel tlpLeft;
        private GroupBox grpAccount;
        private TableLayoutPanel tlpAccount;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private FlowLayoutPanel flpPasswordOpts;
        private CheckBox chkShowPassword;
        private CheckBox chkRememberPassword;
        private Label lblDisplayName;
        private TextBox txtDisplayName;
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblSecurity;
        private ComboBox cboSecurity;
        private LinkLabel lnkAppPassword;
        private GroupBox grpAttach;
        private TableLayoutPanel tlpAttach;
        private ListView lvAttachments;
        private ColumnHeader colFileName;
        private ColumnHeader colFileSize;
        private FlowLayoutPanel flpAttachButtons;
        private Button btnAddFile;
        private Button btnRemoveFile;
        private Button btnClearFiles;
        private Label lblTotalSize;
        private TableLayoutPanel tlpRight;
        private GroupBox grpCompose;
        private TableLayoutPanel tlpCompose;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblCc;
        private TextBox txtCc;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private CheckBox chkHtml;
        private TextBox txtBody;
        private FlowLayoutPanel flpButtons;
        private Button btnSend;
        private Button btnNew;
        private Button btnSample;
        private Button btnPreviewMime;
        private Button btnSaveLog;
        private GroupBox grpLog;
        private TextBox txtLog;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripProgressBar progressBar;
    }
}
