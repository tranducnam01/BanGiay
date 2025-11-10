using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using System.Net.Mail;
using System.Net;
// Thêm thư viện cấu hình (nếu cần thiết, nhưng thường không cần cho SmtpClient tự động)
using System.Configuration;
using System;

namespace ProjectBanHang.Identity
{
    public class EmailService : IIdentityMessageService
    {
        public async Task SendAsync(IdentityMessage message)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress("ducok0122@gmail.com", "EnzoSport"),
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(message.Destination);

            using (var smtpClient = new SmtpClient())
            {
                smtpClient.Timeout = 30000; // 30 giây

                try
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL] Đang gửi tới: {message.Destination}");
                    await smtpClient.SendMailAsync(mailMessage);
                    System.Diagnostics.Debug.WriteLine("[EMAIL] GỬI THÀNH CÔNG!");
                }
                catch (SmtpException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SMTP LỖI] {ex.StatusCode}: {ex.Message}");
                    throw; // Ném lỗi để controller bắt
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL LỖI] {ex.Message}");
                    throw;
                }
            }
        }
    }
}