using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectBanHang.Models
{
    public class CheckoutViewModel
    {
        public Cart Cart { get; set; }
        public List<BuyNowItemViewModel> BuyNowItems { get; set; }
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        public string VnpBankCode { get; set; } // Mã ngân hàng cho VNPAY (VD: VNPAYQR, VCB, VIB)

        public string TypePaymentVN { get; set; } // Loại thanh toán VNPAY: 0 (Mặc định), 1 (VNPAYQR), 2 (Ngân hàng nội địa), 3 (Thẻ quốc tế)

        [Required(ErrorMessage = "Vui lòng chọn ngôn ngữ")]
        public string Locale { get; set; } // Ngôn ngữ: "vn" (Tiếng Việt) hoặc "en" (Tiếng Anh)

        public class BuyNowItemViewModel
        {
            public int ProductId { get; set; }
            public string ProductTitle { get; set; }
            public string Size { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public List<ProductImage> ProductImages { get; set; }
        }
    }
}