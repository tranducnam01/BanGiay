using System;
using System.Web;

namespace ProjectBanHang.Services
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(HttpContextBase httpContext, VnPaymentRequestModel paymentModel);
        VnPaymentResponseModel PaymentExecute(System.Collections.Specialized.NameValueCollection query);
    }

    public class VnPaymentRequestModel
    {
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Description { get; set; }
        public string FullName { get; set; }
        public int OrderId { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Locale { get; set; }
        public string BankCode { get; set; }
    }

    public class VnPaymentResponseModel
    {
        public string VnPayResponseCode { get; set; }
        public long OrderId { get; set; }
        public long VnpayTranId { get; set; }
        public decimal Amount { get; set; }
        public string BankCode { get; set; }
        public string TmnCode { get; set; }
    }
}