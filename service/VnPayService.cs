using System;
using System.Configuration;
using System.Web;
using VNPAY_CS_ASPX;

namespace ProjectBanHang.Services
{
    public class VnPayService : IVnPayService
    {
        private readonly string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
        private readonly string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
        private readonly string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
        private readonly string vnp_ReturnUrl = ConfigurationManager.AppSettings["vnp_ReturnUrl"];
        private readonly string vnp_IpnUrl = ConfigurationManager.AppSettings["vnp_IpnUrl"];

        public string CreatePaymentUrl(HttpContextBase httpContext, VnPaymentRequestModel paymentModel)
        {
            var vnpay = new VnPayLibrary();
            var vnpTxnRef = $"{paymentModel.OrderId}_{Guid.NewGuid().ToString().Substring(0, 8)}";
            long vnpAmount = Convert.ToInt64(Math.Round(paymentModel.Amount, 2) * 100);

            vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnpay.AddRequestData("vnp_Amount", vnpAmount.ToString());
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_TxnRef", vnpTxnRef);
            vnpay.AddRequestData("vnp_OrderInfo", paymentModel.Description);
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_Locale", paymentModel.Locale ?? "vn");
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
            vnpay.AddRequestData("vnp_IpnUrl", vnp_IpnUrl);
            vnpay.AddRequestData("vnp_CreateDate", paymentModel.CreatedDate.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_ExpireDate", DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_IpAddr", GetIpAddress(httpContext));

            // Thông tin hóa đơn
            vnpay.AddRequestData("vnp_Bill_Mobile", paymentModel.PhoneNumber ?? "");
            vnpay.AddRequestData("vnp_Bill_Email", paymentModel.Email ?? "");
            var fullName = paymentModel.FullName?.Trim();
            if (!string.IsNullOrEmpty(fullName))
            {
                var indexof = fullName.IndexOf(' ');
                if (indexof > 0)
                {
                    vnpay.AddRequestData("vnp_Bill_FirstName", fullName.Substring(0, indexof));
                    vnpay.AddRequestData("vnp_Bill_LastName", fullName.Substring(indexof + 1));
                }
                else
                {
                    vnpay.AddRequestData("vnp_Bill_FirstName", fullName);
                    vnpay.AddRequestData("vnp_Bill_LastName", "");
                }
            }
            vnpay.AddRequestData("vnp_Bill_Address", paymentModel.Address ?? "");
            vnpay.AddRequestData("vnp_Bill_City", "");
            vnpay.AddRequestData("vnp_Bill_Country", "VN");
            vnpay.AddRequestData("vnp_Bill_State", "");

            // Thông tin hóa đơn (giả lập, có thể tùy chỉnh nếu cần)
            vnpay.AddRequestData("vnp_Inv_Phone", paymentModel.PhoneNumber ?? "");
            vnpay.AddRequestData("vnp_Inv_Email", paymentModel.Email ?? "");
            vnpay.AddRequestData("vnp_Inv_Customer", paymentModel.FullName ?? "");
            vnpay.AddRequestData("vnp_Inv_Address", paymentModel.Address ?? "");
            vnpay.AddRequestData("vnp_Inv_Company", "");
            vnpay.AddRequestData("vnp_Inv_Taxcode", "");
            vnpay.AddRequestData("vnp_Inv_Type", "I");

            if (!string.IsNullOrEmpty(paymentModel.BankCode))
            {
                vnpay.AddRequestData("vnp_BankCode", paymentModel.BankCode);
            }

            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
            System.Diagnostics.Debug.WriteLine($"URL VNPAY: {paymentUrl}");
            return paymentUrl;
        }

        public VnPaymentResponseModel PaymentExecute(System.Collections.Specialized.NameValueCollection query)
        {
            VnPayLibrary vnpay = new VnPayLibrary();

            foreach (string key in query.AllKeys)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, query[key]);
                }
            }

            long orderId = Convert.ToInt64(vnpay.GetResponseData("vnp_TxnRef").Split('_')[0]);
            long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            string vnp_SecureHash = vnpay.GetResponseData("vnp_SecureHash");
            long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;
            string vnp_TmnCode = vnpay.GetResponseData("vnp_TmnCode");
            string vnp_BankCode = vnpay.GetResponseData("vnp_BankCode");

            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

            if (!checkSignature)
            {
                System.Diagnostics.Debug.WriteLine($"Chữ ký VNPAY không hợp lệ: OrderId={orderId}");
                return new VnPaymentResponseModel { VnPayResponseCode = "97", OrderId = orderId };
            }

            return new VnPaymentResponseModel
            {
                VnPayResponseCode = vnp_ResponseCode,
                OrderId = orderId,
                VnpayTranId = vnpayTranId,
                Amount = vnp_Amount,
                BankCode = vnp_BankCode,
                TmnCode = vnp_TmnCode
            };
        }

        private string GetIpAddress(HttpContextBase context)
        {
            string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0)
                {
                    return addresses[0];
                }
            }

            return context.Request.ServerVariables["REMOTE_ADDR"] ?? "127.0.0.1";
        }
    }
}