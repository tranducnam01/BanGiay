# EnzoSport - E-Commerce Shoe Store

EnzoSport là một ứng dụng Web Thương mại điện tử được phát triển bằng **ASP.NET MVC**, chuyên cung cấp và kinh doanh các sản phẩm giày thể thao. Dự án bao gồm giao diện mua sắm cho khách hàng và hệ thống quản trị (Admin Panel) toàn diện.

## 🚀 Các công nghệ sử dụng (Tech Stack)

*   **Backend:** C#, ASP.NET MVC 5, .NET Framework.
*   **Database:** SQL Server, Entity Framework (ORM).
*   **Authentication:** ASP.NET Identity, OWIN.
*   **Frontend:** HTML5, CSS3, Bootstrap, JavaScript, jQuery, AJAX.
*   **Thanh toán:** Tích hợp API VNPAY (VnPayLibrary).
*   **Khác:** Gửi Email tự động (SMTP Gmail), Custom CAPTCHA generator.

## 🌟 Tính năng nổi bật (Key Features)

### Dành cho Khách hàng (Customer)
*   **Xác thực & Bảo mật:** Đăng nhập, Đăng ký, Quên mật khẩu. Tích hợp mã CAPTCHA chống spam và **Xác thực 2 lớp (2FA)** qua Email.
*   **Duyệt sản phẩm:** Xem danh sách sản phẩm, phân loại theo Danh mục, Thương hiệu.
*   **Chi tiết sản phẩm:** Xem thông tin, chọn kích cỡ (size giày - quản lý tồn kho theo size) và xem thư viện ảnh sản phẩm.
*   **Giỏ hàng (Shopping Cart):** Thêm, sửa, xóa sản phẩm trong giỏ hàng không cần reload trang (AJAX).
*   **Thanh toán (Checkout):** 
    *   Hỗ trợ đặt hàng trực tiếp (Mua ngay) hoặc qua giỏ hàng.
    *   Thanh toán trực tuyến an toàn qua **Cổng thanh toán VNPAY**.
*   **Lịch sử đơn hàng:** Theo dõi trạng thái các đơn hàng đã đặt. Nhận email thông báo khi đặt hàng và thanh toán thành công.

### Dành cho Quản trị viên (Admin)
*   **Quản lý Sản phẩm (Product Management):** Thêm, sửa, xóa sản phẩm. Hỗ trợ upload nhiều ảnh cùng lúc, cấu hình biến thể sản phẩm (Size & Số lượng tồn kho), thiết lập giá khuyến mãi.
*   **Quản lý Danh mục & Thương hiệu:** Tạo và phân cấp các danh mục giày, hãng giày.
*   **Quản lý Đơn hàng:** Xem chi tiết, theo dõi trạng thái đơn hàng và lịch sử thanh toán của khách hàng.
*   **Quản lý Người dùng & Phân quyền:** Quản lý tài khoản khách hàng và cấp quyền (Admin/Customer).

## 👨‍💻 Vai trò đóng góp (My Contributions)

Trong dự án này, tôi đảm nhận vai trò **Full-stack Developer** với các đóng góp chính:
*   Thiết kế kiến trúc cơ sở dữ liệu và ánh xạ mô hình bằng Entity Framework.
*   Xây dựng luồng đăng nhập/đăng ký an toàn với ASP.NET Identity, tự viết thuật toán tạo hình ảnh CAPTCHA và thiết lập luồng gửi OTP (2FA) qua Email.
*   Phát triển tính năng Giỏ hàng thông minh sử dụng jQuery AJAX để tối ưu UI/UX.
*   Nghiên cứu tài liệu và tích hợp thành công cổng thanh toán VNPAY vào hệ thống.
*   Xây dựng bộ controller và view (CRUD) cho toàn bộ trang Admin.

## ⚙️ Cài đặt & Khởi chạy (Setup Instructions)

1. **Clone dự án:**
   ```bash
   git clone https://github.com/your-username/EnzoSport.git
   ```
2. **Cấu hình Cơ sở dữ liệu:**
   * Mở file `Web.config`.
   * Cập nhật chuỗi kết nối `DefaultConnection` và `ProDBContext` khớp với SQL Server cục bộ của bạn.
   * Mở **Package Manager Console** trong Visual Studio và chạy lệnh:
     ```powershell
     Update-Database
     ```
3. **Cấu hình Email (Cho 2FA & Đơn hàng):**
   * Thay đổi thông tin tài khoản SMTP trong các Controller liên quan (`AccountController.cs`, `CartController.cs`):
     ```csharp
     // Ví dụ cấu hình
     new NetworkCredential("your-email@gmail.com", "your-app-password")
     ```
4. **Cấu hình VNPAY:**
   * Cập nhật các keys trong `Web.config` (vnp_TmnCode, vnp_HashSecret) bằng thông tin từ VNPAY Sandbox.
5. **Khởi chạy:**
   * Nhấn `F5` hoặc IIS Express trên Visual Studio để chạy dự án.

## 📸 Ảnh minh họa (Screenshots)

*(Bạn có thể upload hình ảnh giao diện thực tế của dự án, trang chủ, trang thanh toán, giỏ hàng... và chèn link vào đây)*

---
*Dự án được thực hiện nhằm mục đích học tập và tích lũy kinh nghiệm lập trình ASP.NET MVC.*
