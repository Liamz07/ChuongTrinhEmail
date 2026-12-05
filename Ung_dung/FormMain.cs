using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ung_dung
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtAppPass.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                ofd.Filter = "Tất cả tệp (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAttachment.Text = ofd.FileName;
                }
            }
        }

        private void btnClearFile_Click(object sender, EventArgs e)
        {
            txtAttachment.Clear();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtAppPass.Text.Trim().Replace(" ", "");
            string toInput = txtTo.Text.Trim();
            string subject = txtSubject.Text;
            string body = txtBody.Text;
            string attachmentPath = txtAttachment.Text.Trim();

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(toInput))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Email gửi, App Password và Email nhận.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string[] recipients = toInput.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (recipients.Length == 0)
            {
                MessageBox.Show(
                    "Địa chỉ email nhận không hợp lệ.",
                    "Lỗi địa chỉ email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!string.IsNullOrEmpty(attachmentPath) && !File.Exists(attachmentPath))
            {
                MessageBox.Show(
                    "Tệp đính kèm không tồn tại trên máy.",
                    "Lỗi tệp đính kèm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            SetBusyState(true, "Đang gửi email qua smtp.gmail.com:587...", Color.FromArgb(148, 156, 173));

            try
            {
                await Task.Run(() => SendMailViaGmail(fromEmail, appPassword, recipients, subject, body, attachmentPath));

                SetBusyState(false, "Gửi email thành công.", Color.FromArgb(74, 222, 128));
                MessageBox.Show(
                    "Email đã được gửi thành công!",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (FormatException)
            {
                SetBusyState(false, "Địa chỉ email không đúng định dạng.", Color.FromArgb(248, 113, 113));
                MessageBox.Show(
                    "Vui lòng kiểm tra lại định dạng Email gửi hoặc Email nhận.",
                    "Lỗi định dạng email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                SetBusyState(false, "Gửi email thất bại.", Color.FromArgb(248, 113, 113));
                MessageBox.Show(
                    "Không thể gửi email:\n" + ex.Message,
                    "Lỗi gửi mail",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void SendMailViaGmail(
            string fromEmail,
            string appPassword,
            string[] recipients,
            string subject,
            string body,
            string attachmentPath)
        {
            Attachment attachment = null;

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail, fromEmail, Encoding.UTF8);

                    foreach (string rawAddr in recipients)
                    {
                        string addr = rawAddr.Trim();
                        if (!string.IsNullOrEmpty(addr))
                        {
                            mail.To.Add(new MailAddress(addr));
                        }
                    }

                    mail.Subject = subject;
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.Body = body;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    if (!string.IsNullOrEmpty(attachmentPath))
                    {
                        attachment = new Attachment(attachmentPath);
                        mail.Attachments.Add(attachment);
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.Timeout = 15000;
                        smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                        smtp.Send(mail);
                    }
                }
            }
            finally
            {
                attachment?.Dispose();
            }
        }

        private void SetBusyState(bool isBusy, string statusText, Color statusColor)
        {
            btnSend.Enabled = !isBusy;
            btnBrowse.Enabled = !isBusy;
            btnClearFile.Enabled = !isBusy;
            txtFrom.Enabled = !isBusy;
            txtAppPass.Enabled = !isBusy;
            txtTo.Enabled = !isBusy;
            txtSubject.Enabled = !isBusy;
            txtBody.Enabled = !isBusy;
            lblStatus.Text = statusText;
            lblStatus.ForeColor = statusColor;
        }
    }
}