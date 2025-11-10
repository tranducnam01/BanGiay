using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace ProjectBanHang.ViewModel
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Username cannot be blank")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password cannot be blank")]
        public string Password { get; set; }
        [Required(ErrorMessage = "ConfirmPassword cannot be blank")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match. ")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Email cannot be blank")]
        [EmailAddress(ErrorMessage = "Invalid Email.")]
        public string Email { get; set; }
        public string Mobile { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; }
        public string City { get; set; }

        [Required(ErrorMessage = "Vui lòng đồng ý với Điều khoản dịch vụ để tiếp tục đăng ký.")]
        public bool TermsAccepted { get; set; }

    }
}