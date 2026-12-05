namespace Ung_dung
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlContent;
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblAppPass;
        private TextBox txtAppPass;
        private CheckBox chkShowPass;

        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;

        private Label lblAttachment;
        private TextBox txtAttachment;
        private Button btnBrowse;
        private Button btnClearFile;

        private Label lblBody;
        private TextBox txtBody;

        private Panel pnlFooter;
        private Label lblStatus;
        private Button btnSend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlContent = new Panel();
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblAppPass = new Label();
            txtAppPass = new TextBox();
            chkShowPass = new CheckBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblAttachment = new Label();
            txtAttachment = new TextBox();
            btnBrowse = new Button();
            btnClearFile = new Button();
            lblBody = new Label();
            txtBody = new TextBox();
            pnlFooter = new Panel();
            lblStatus = new Label();
            btnSend = new Button();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(27, 30, 38);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(24, 12, 24, 10);
            pnlHeader.Size = new Size(756, 68);
            pnlHeader.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 156, 173);
            lblSubtitle.Location = new Point(24, 38);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(349, 20);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Gmail SMTP (587 / STARTTLS) • UTF-8 • Attachment";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(235, 238, 245);
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(222, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "SMTP Mail Sender";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(18, 20, 26);
            pnlContent.Controls.Add(lblFrom);
            pnlContent.Controls.Add(txtFrom);
            pnlContent.Controls.Add(lblAppPass);
            pnlContent.Controls.Add(txtAppPass);
            pnlContent.Controls.Add(chkShowPass);
            pnlContent.Controls.Add(lblTo);
            pnlContent.Controls.Add(txtTo);
            pnlContent.Controls.Add(lblSubject);
            pnlContent.Controls.Add(txtSubject);
            pnlContent.Controls.Add(lblAttachment);
            pnlContent.Controls.Add(txtAttachment);
            pnlContent.Controls.Add(btnBrowse);
            pnlContent.Controls.Add(btnClearFile);
            pnlContent.Controls.Add(lblBody);
            pnlContent.Controls.Add(txtBody);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 68);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24, 16, 24, 12);
            pnlContent.Size = new Size(756, 424);
            pnlContent.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9.5F);
            lblFrom.ForeColor = Color.FromArgb(148, 156, 173);
            lblFrom.Location = new Point(24, 14);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(129, 21);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Email gửi (Gmail)";
            // 
            // txtFrom
            // 
            txtFrom.BackColor = Color.FromArgb(35, 39, 49);
            txtFrom.BorderStyle = BorderStyle.FixedSingle;
            txtFrom.Font = new Font("Segoe UI", 10F);
            txtFrom.ForeColor = Color.FromArgb(235, 238, 245);
            txtFrom.Location = new Point(24, 36);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(316, 30);
            txtFrom.TabIndex = 1;
            // 
            // lblAppPass
            // 
            lblAppPass.AutoSize = true;
            lblAppPass.Font = new Font("Segoe UI", 9.5F);
            lblAppPass.ForeColor = Color.FromArgb(148, 156, 173);
            lblAppPass.Location = new Point(416, 14);
            lblAppPass.Name = "lblAppPass";
            lblAppPass.Size = new Size(178, 21);
            lblAppPass.TabIndex = 2;
            lblAppPass.Text = "App Password (16 ký tự)";
            // 
            // txtAppPass
            // 
            txtAppPass.BackColor = Color.FromArgb(35, 39, 49);
            txtAppPass.BorderStyle = BorderStyle.FixedSingle;
            txtAppPass.Font = new Font("Segoe UI", 10F);
            txtAppPass.ForeColor = Color.FromArgb(235, 238, 245);
            txtAppPass.Location = new Point(416, 36);
            txtAppPass.Name = "txtAppPass";
            txtAppPass.Size = new Size(242, 30);
            txtAppPass.TabIndex = 3;
            txtAppPass.UseSystemPasswordChar = true;
            // 
            // chkShowPass
            // 
            chkShowPass.Font = new Font("Segoe UI", 9F);
            chkShowPass.ForeColor = Color.FromArgb(148, 156, 173);
            chkShowPass.Location = new Point(668, 40);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(64, 22);
            chkShowPass.TabIndex = 4;
            chkShowPass.Text = "Hiện";
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9.5F);
            lblTo.ForeColor = Color.FromArgb(148, 156, 173);
            lblTo.Location = new Point(24, 76);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(87, 21);
            lblTo.TabIndex = 5;
            lblTo.Text = "Email nhận";
            // 
            // txtTo
            // 
            txtTo.BackColor = Color.FromArgb(35, 39, 49);
            txtTo.BorderStyle = BorderStyle.FixedSingle;
            txtTo.Font = new Font("Segoe UI", 10F);
            txtTo.ForeColor = Color.FromArgb(235, 238, 245);
            txtTo.Location = new Point(24, 98);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(708, 30);
            txtTo.TabIndex = 6;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 9.5F);
            lblSubject.ForeColor = Color.FromArgb(148, 156, 173);
            lblSubject.Location = new Point(24, 138);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(187, 21);
            lblSubject.TabIndex = 7;
            lblSubject.Text = "Tiêu đề (hỗ trợ tiếng Việt)";
            // 
            // txtSubject
            // 
            txtSubject.BackColor = Color.FromArgb(35, 39, 49);
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.Font = new Font("Segoe UI", 10F);
            txtSubject.ForeColor = Color.FromArgb(235, 238, 245);
            txtSubject.Location = new Point(24, 160);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(708, 30);
            txtSubject.TabIndex = 8;
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.Font = new Font("Segoe UI", 9.5F);
            lblAttachment.ForeColor = Color.FromArgb(148, 156, 173);
            lblAttachment.Location = new Point(24, 200);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(104, 21);
            lblAttachment.TabIndex = 9;
            lblAttachment.Text = "Tệp đính kèm";
            // 
            // txtAttachment
            // 
            txtAttachment.BackColor = Color.FromArgb(35, 39, 49);
            txtAttachment.BorderStyle = BorderStyle.FixedSingle;
            txtAttachment.Font = new Font("Segoe UI", 10F);
            txtAttachment.ForeColor = Color.FromArgb(235, 238, 245);
            txtAttachment.Location = new Point(24, 222);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(526, 30);
            txtAttachment.TabIndex = 10;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(48, 54, 68);
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(52, 58, 72);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBrowse.ForeColor = Color.FromArgb(235, 238, 245);
            btnBrowse.Location = new Point(558, 221);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(92, 30);
            btnBrowse.TabIndex = 11;
            btnBrowse.Text = "Chọn tệp";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnClearFile
            // 
            btnClearFile.BackColor = Color.FromArgb(27, 30, 38);
            btnClearFile.Cursor = Cursors.Hand;
            btnClearFile.FlatAppearance.BorderColor = Color.FromArgb(52, 58, 72);
            btnClearFile.FlatStyle = FlatStyle.Flat;
            btnClearFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearFile.ForeColor = Color.FromArgb(148, 156, 173);
            btnClearFile.Location = new Point(658, 221);
            btnClearFile.Name = "btnClearFile";
            btnClearFile.Size = new Size(74, 30);
            btnClearFile.TabIndex = 12;
            btnClearFile.Text = "Xóa";
            btnClearFile.UseVisualStyleBackColor = false;
            btnClearFile.Click += btnClearFile_Click;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Font = new Font("Segoe UI", 9.5F);
            lblBody.ForeColor = Color.FromArgb(148, 156, 173);
            lblBody.Location = new Point(24, 262);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(202, 21);
            lblBody.TabIndex = 13;
            lblBody.Text = "Nội dung (hỗ trợ tiếng Việt)";
            // 
            // txtBody
            // 
            txtBody.BackColor = Color.FromArgb(35, 39, 49);
            txtBody.BorderStyle = BorderStyle.FixedSingle;
            txtBody.Font = new Font("Segoe UI", 10F);
            txtBody.ForeColor = Color.FromArgb(235, 238, 245);
            txtBody.Location = new Point(24, 284);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(708, 125);
            txtBody.TabIndex = 14;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(27, 30, 38);
            pnlFooter.Controls.Add(lblStatus);
            pnlFooter.Controls.Add(btnSend);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 492);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(24, 12, 24, 12);
            pnlFooter.Size = new Size(756, 58);
            pnlFooter.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(148, 156, 173);
            lblStatus.Location = new Point(24, 20);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(520, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Sẵn sàng";
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(59, 130, 246);
            btnSend.Cursor = Cursors.Hand;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(612, 13);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(120, 32);
            btnSend.TabIndex = 1;
            btnSend.Text = "Gửi email";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 20, 26);
            ClientSize = new Size(756, 550);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SMTP Mail Sender";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}