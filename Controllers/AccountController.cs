using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProjectBanHang.ViewModel;
using ProjectBanHang.Identity;
using System.Web.Helpers;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin; 
using Microsoft.Owin;
using Newtonsoft.Json.Linq;
using System.Configuration;
using System.Net;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ProjectBanHang.Controllers
{

    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Throttle(Name = "LoginThrottle", Seconds = 60, Requests = 10)]
        public ActionResult Register(RegisterVM rvm)
        {
            if (!rvm.TermsAccepted)
            {
                ModelState.AddModelError("TermsAccepted", "Vui lòng đồng ý với Điều khoản dịch vụ để tiếp tục đăng ký.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    System.Diagnostics.Debug.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
                return View(rvm);
            }

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            bool hasDuplicate = false;

            var existingUserByUsername = userManager.FindByName(rvm.Username);
            if (existingUserByUsername != null)
            {
                ModelState.AddModelError("Username", "Tên tài khoản này đã tồn tại. Vui lòng chọn tên khác.");
                hasDuplicate = true;
            }

            var existingUserByEmail = userManager.FindByEmail(rvm.Email);
            if (existingUserByEmail != null)
            {
                ModelState.AddModelError("Email", "Địa chỉ Email này đã được đăng ký.");
                hasDuplicate = true;
            }

            var existingUserByMobile = userManager.Users.FirstOrDefault(u => u.PhoneNumber == rvm.Mobile);
            if (existingUserByMobile != null)
            {
                ModelState.AddModelError("Mobile", "Số điện thoại này đã được đăng ký.");
                hasDuplicate = true;
            }

            if (hasDuplicate)
            {
                return View(rvm);
            }

            var user = new AppUser()
            {
                Email = rvm.Email,
                UserName = rvm.Username,
                City = rvm.City,
                Birthday = rvm.DateOfBirth,
                Address = rvm.Address,
                PhoneNumber = rvm.Mobile,
            };

            IdentityResult identityResult = userManager.Create(user, rvm.Password);

            if (identityResult.Succeeded)
            {
                userManager.AddToRole(user.Id, "Customer");

                var authenManager = HttpContext.GetOwinContext().Authentication;
                var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                authenManager.SignIn(new AuthenticationProperties(), userIdentity);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                foreach (var error in identityResult.Errors)
                {
                    ModelState.AddModelError("", error);
                }
                return View(rvm);
            }
        }
        public ActionResult Login()
        {
            // Show captcha if failed attempts in this session >= 5
            var failedAttempts = (int?)Session["LoginFailedAttempts"] ?? 0;
            ViewBag.ShowCaptcha = failedAttempts >= 3;
            
            // Generate new CAPTCHA code if needed
            if (ViewBag.ShowCaptcha == true && Session["CaptchaCode"] == null)
            {
                GenerateCaptchaCode();
            }
            
            return View();
        }

        // Tạo mã CAPTCHA ngẫu nhiên
        private string GenerateCaptchaCode()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            Random random = new Random((int)DateTime.Now.Ticks);
            string captchaCode = new string(Enumerable.Repeat(chars, 5)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            Session["CaptchaCode"] = captchaCode;
            return captchaCode;
        }

        // Tạo ảnh CAPTCHA với nhiều yếu tố random
        public ActionResult GenerateCaptcha()
        {
            // Luôn tạo mã CAPTCHA mới khi generate image
            string captchaCode = GenerateCaptchaCode();

            // Tạo bitmap với kích thước 180x60 (tăng kích thước để đẹp hơn)
            Bitmap bitmap = new Bitmap(180, 60);
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Random màu nền nhạt
            Random random = new Random((int)DateTime.Now.Ticks);
            Color[] lightColors = { Color.LightBlue, Color.LightGreen, Color.LightYellow, Color.Lavender, Color.MistyRose };
            graphics.Clear(lightColors[random.Next(lightColors.Length)]);

            // Vẽ nền nhiễu với màu random
            Pen[] noisePens = {
                new Pen(Color.FromArgb(150, Color.Gray)),
                new Pen(Color.FromArgb(150, Color.LightGray)),
                new Pen(Color.FromArgb(150, Color.DarkGray))
            };
            for (int i = 0; i < 25; i++)
            {
                Pen pen = noisePens[random.Next(noisePens.Length)];
                graphics.DrawLine(pen, 
                    random.Next(0, 180), random.Next(0, 60), 
                    random.Next(0, 180), random.Next(0, 60));
            }

            // Vẽ text CAPTCHA với các yếu tố random
            string[] fonts = { "Arial", "Times New Roman", "Verdana", "Courier New", "Comic Sans MS" };
            string selectedFont = fonts[random.Next(fonts.Length)];
            int fontSize = random.Next(20, 28); // Font size random từ 20-28
            Font font = new Font(selectedFont, fontSize, FontStyle.Bold);

            // Random màu cho từng ký tự
            Color[] textColors = { Color.Blue, Color.Red, Color.DarkGreen, Color.Purple, Color.DarkOrange, Color.Brown };
            
            float xPos = 15;
            for (int i = 0; i < captchaCode.Length; i++)
            {
                // Random màu cho mỗi ký tự
                SolidBrush brush = new SolidBrush(textColors[random.Next(textColors.Length)]);
                
                // Random độ nghiêng cho mỗi ký tự
                float angle = random.Next(-15, 16); // Nghiêng từ -15 đến +15 độ
                
                // Vẽ từng ký tự với độ nghiêng
                graphics.TranslateTransform(xPos + 15, 30);
                graphics.RotateTransform(angle);
                graphics.DrawString(captchaCode[i].ToString(), font, brush, -10, -15);
                graphics.ResetTransform();
                
                xPos += 30 + random.Next(-5, 5); // Vị trí random một chút
                brush.Dispose();
            }

            // Thêm nhiễu điểm ảnh với màu random
            Color[] noiseColors = { Color.Gray, Color.LightGray, Color.DarkGray, Color.Black };
            for (int i = 0; i < 150; i++)
            {
                Color noiseColor = noiseColors[random.Next(noiseColors.Length)];
                bitmap.SetPixel(random.Next(0, 180), random.Next(0, 60), 
                    Color.FromArgb(100, noiseColor));
            }

            // Thêm đường cong nhiễu
            for (int i = 0; i < 5; i++)
            {
                using (Pen curvedPen = new Pen(Color.FromArgb(80, Color.Gray), 1))
                {
                    graphics.DrawBezier(curvedPen,
                        new Point(random.Next(0, 180), random.Next(0, 60)),
                        new Point(random.Next(0, 180), random.Next(0, 60)),
                        new Point(random.Next(0, 180), random.Next(0, 60)),
                        new Point(random.Next(0, 180), random.Next(0, 60)));
                }
            }

            // Lưu vào memory stream
            byte[] imageBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, ImageFormat.Png);
                imageBytes = ms.ToArray();
            }

            // Giải phóng tài nguyên
            foreach (Pen pen in noisePens)
            {
                pen.Dispose();
            }
            graphics.Dispose();
            bitmap.Dispose();
            font.Dispose();

            return File(imageBytes, "image/png");
        }

        // Validate CAPTCHA
        private bool ValidateCaptcha(string userInput)
        {
            string sessionCaptcha = Session["CaptchaCode"] as string;
            if (string.IsNullOrEmpty(sessionCaptcha) || string.IsNullOrEmpty(userInput))
                return false;

            // So sánh không phân biệt hoa thường
            bool isValid = sessionCaptcha.Equals(userInput, StringComparison.OrdinalIgnoreCase);
            
            // Xóa CAPTCHA sau khi validate (dù đúng hay sai)
            Session["CaptchaCode"] = null;
            
            return isValid;
        }
        [HttpPost]
        [Throttle(Name = "LoginThrottle", Seconds = 60, Requests = 20)]
        public ActionResult Login(LoginVM lvm)
        {
            var failedAttempts = (int?)Session["LoginFailedAttempts"] ?? 0;
            bool requireCaptcha = failedAttempts >= 5;
            ViewBag.ShowCaptcha = requireCaptcha;

            // Nếu yêu cầu CAPTCHA, validate trước khi kiểm tra thông tin đăng nhập
            if (requireCaptcha)
            {
                // Đọc CaptchaCode từ model hoặc Request.Form
                string captchaInput = lvm.CaptchaCode ?? Request.Form["CaptchaCode"];
                
                if (string.IsNullOrEmpty(captchaInput))
                {
                    ModelState.AddModelError("CaptchaCode", "Vui lòng nhập mã xác nhận.");
                    GenerateCaptchaCode(); // Tạo mã CAPTCHA mới
                    return View(lvm);
                }

                if (!ValidateCaptcha(captchaInput))
                {
                    ModelState.AddModelError("CaptchaCode", "Mã xác nhận không đúng. Vui lòng thử lại.");
                    GenerateCaptchaCode(); // Tạo mã CAPTCHA mới
                    return View(lvm);
                }
            }

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);
            var user = userManager.Find(lvm.Username, lvm.Password);
            if (user != null)
            {
                var authenManager = HttpContext.GetOwinContext().Authentication;
                var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                authenManager.SignIn(new AuthenticationProperties(), userIdentity);

                // Reset failed attempts on successful login
                Session["LoginFailedAttempts"] = 0;
                Session["CaptchaCode"] = null; // Xóa CAPTCHA code
                
                if (userManager.IsInRole(user.Id, "Admin"))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }

            }
            else
            {
                // Increment failed attempts and show captcha after 5
                failedAttempts++;
                Session["LoginFailedAttempts"] = failedAttempts;
                ViewBag.ShowCaptcha = failedAttempts >= 5;
                
                // Tạo mã CAPTCHA mới nếu cần
                if (ViewBag.ShowCaptcha == true)
                {
                    GenerateCaptchaCode();
                }
                
                ModelState.AddModelError("myError", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(lvm);
            }
        }

        public ActionResult Logout()
        {
            var authenManager = HttpContext.GetOwinContext().Authentication;
            authenManager.SignOut();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Throttle(Name = "LoginThrottle", Seconds = 60, Requests = 10)]
        public ActionResult ChangePassword(ChangePasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại.";
                return View(model);
            }

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để đổi mật khẩu.";
                return View(model);
            }

            var user = userManager.FindById(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản.";
                return View(model);
            }

            if (!Crypto.VerifyHashedPassword(user.PasswordHash, model.OldPassword))
            {
                TempData["ErrorMessage"] = "Mật khẩu cũ không đúng.";
                return View(model);
            }

            user.PasswordHash = Crypto.HashPassword(model.NewPassword);
            var result = userManager.Update(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = string.Join(" ", result.Errors);
            }

            return View(model);
        }
        [HttpGet]
        public ActionResult Profile()
        {
            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = userManager.FindById(userId);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new ProfileVM
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                Birthday = user.Birthday // Đảm bảo lấy giá trị từ database
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Profile(ProfileVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại.";
                return View(model);
            }

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để chỉnh sửa thông tin.";
                return View(model);
            }

            var user = userManager.FindById(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản.";
                return View(model);
            }

            // Cập nhật thông tin người dùng
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.City = model.City;
            user.Birthday = model.Birthday; // Lưu ngày sinh

            var result = userManager.Update(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = string.Join(" ", result.Errors);
            }

            return View(model);
        }
        // GET: Account/ForgotPassword
        public ActionResult ForgotPassword()
        {
            return View();
        }
        private string GenerateRandomPassword(int length = 8)
        {
            const string valid = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%&";
            var random = new Random();
            var result = new char[length];

            for (int i = 0; i < length; i++)
            {
                result[i] = valid[random.Next(valid.Length)];
            }

            return new string(result);
        }
        // POST: Account/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            var user = await userManager.FindByNameAsync(model.Username);
            if (user == null || user.Email != model.Email)
            {
                ModelState.AddModelError("myError", "Tên đăng nhập hoặc Email không đúng.");
                return View(model);
            }

            // Tạo mật khẩu mới 8 ký tự
            string newPassword = GenerateRandomPassword(8);

            // Xóa mật khẩu cũ
            var removeResult = await userManager.RemovePasswordAsync(user.Id);
            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError("myError", "Lỗi hệ thống khi xử lý mật khẩu.");
                return View(model);
            }

            // Đặt mật khẩu mới
            var addResult = await userManager.AddPasswordAsync(user.Id, newPassword);
            if (!addResult.Succeeded)
            {
                ModelState.AddModelError("myError", "Không thể cập nhật mật khẩu mới.");
                return View(model);
            }

            // === GỬI EMAIL (CÓ BẮT LỖI) ===
            string subject = "Mật khẩu mới - ProjectBanHang";
            string body = $@"<h3>Chào {user.UserName},</h3>
                     <p>Mật khẩu của bạn đã được đặt lại thành công.</p>
                     <p><strong>Mật khẩu mới:</strong> <span style='font-size:18px; color:#d32f2f; font-weight:bold;'>{newPassword}</span></p>
                     <p>Vui lòng <a href='{Url.Action("Login", "Account", null, Request.Url.Scheme)}'>đăng nhập</a> và đổi mật khẩu ngay để bảo mật tài khoản.</p>
                     <hr/>
                     <small>Nếu bạn không yêu cầu, vui lòng liên hệ hỗ trợ.</small>";

            try
            {
                await userManager.SendEmailAsync(user.Id, subject, body);
                ViewBag.SuccessMessage = "Mật khẩu mới đã được gửi đến email: <strong>" + user.Email + "</strong>. Vui lòng kiểm tra hộp thư (bao gồm Thư rác).";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LỖI GỬI EMAIL] {ex.Message}");
                ViewBag.SuccessMessage = "Mật khẩu đã được cập nhật thành công!<br/>"
                                       + "<strong>Nhưng không thể gửi email.</strong> Vui lòng liên hệ admin để nhận mật khẩu mới.";
            }

            return View(new ForgotPasswordVM());
        }


    }


}