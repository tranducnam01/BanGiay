using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;


namespace ProjectBanHang.Identity
{
    // Giả định AppUser là IdentityUser mặc định
    public class AppUserManager : UserManager<AppUser>
    {
        public AppUserManager(IUserStore<AppUser> store) : base(store)
        {
            
            this.MaxFailedAccessAttemptsBeforeLockout = 5;
            this.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            this.EmailService = new ProjectBanHang.Identity.EmailService();

            // Cấu hình Two-Factor Provider (Không yêu cầu Data Protection Provider)
            this.RegisterTwoFactorProvider("Email Code", new EmailTokenProvider<AppUser>
            {
                Subject = "Security Code",
                BodyFormat = "Your security code is {0}"
            });
        }

        // Phương thức tĩnh này được sử dụng để đăng ký Identity, bao gồm Token Provider.
        public static AppUserManager Create(IdentityFactoryOptions<AppUserManager> options, IOwinContext context)
        {
            // 1. Khởi tạo UserManager
            // Thay UserStore<AppUser> bằng AppUserStore nếu bạn có lớp custom
            var manager = new AppUserManager(new UserStore<AppUser>(context.Get<AppDbContext>()));

            // 2. CẤU HÌNH TOKEN PROVIDER (KHẮC PHỤC LỖI System.NotSupportedException)
            var dataProtectionProvider = options.DataProtectionProvider;

            if (dataProtectionProvider != null)
            {
                // ✅ Đây là nơi duy nhất nên đặt logic này
                // Đăng ký DataProtectorTokenProvider cho các tác vụ như Password Reset
                manager.UserTokenProvider =
                    new DataProtectorTokenProvider<AppUser>(dataProtectionProvider.Create("ASP.NET Identity"));
            }

            // 3. CẤU HÌNH CÁC THIẾT LẬP MẶC ĐỊNH KHÁC (Đã di chuyển một số cấu hình lên constructor)

            // Cấu hình Lockout (có thể lặp lại nếu bạn muốn ghi đè cấu hình constructor)
            manager.UserLockoutEnabledByDefault = true;
            manager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);
            manager.MaxFailedAccessAttemptsBeforeLockout = 5;

            // Cấu hình Email Service (có thể lặp lại nếu chưa cấu hình ở constructor)
            manager.EmailService = new EmailService();

            return manager;
        }
    }
}