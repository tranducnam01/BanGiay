//using ProjectBanHang.Models;
//using System;
//using System.Configuration;
//using System.Linq;
//using System.Web.Mvc;
//using Microsoft.AspNet.Identity;
//using ProjectBanHang.Identity;

//namespace ProjectBanHang.Controllers
//{
//    [Authorize]
//    public class VNPayController : Controller
//    {
//        private readonly ProDBContext db = new ProDBContext();
//        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

//        // POST: VNPay/CreatePayment
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult CreatePayment(int orderId, string vnp_BankCode, string vnp_Locale = "vn")
//        {
//            var order = db.Orders.Find(orderId);
//            if (order == null || order.UserId != User.Identity.GetUserId())
//            {
//                log.Warn($"Invalid order or unauthorized access: OrderId={orderId}, UserId={User.Identity.GetUserId()}");
//                TempData["Error"] = "Đơn hàng không tồn tại hoặc bạn không có quyền truy cập.";
//                return RedirectToAction("Checkout", "Cart");
//            }

//            if (order.TypePayment != "VNPAY")
//            {
//                log.Warn($"Invalid payment method: OrderId={orderId}, TypePayment={order.TypePayment}");
//                TempData["Error"] = "Phương thức thanh toán không hợp lệ.";
//                return RedirectToAction("Checkout", "Cart");
//            }

//            // Tạo bản ghi Payment
//            var payment = new Payment
//            {
//                OrderId = orderId,
//                Amount = order.TotalAmount,
//                PaymentMethod = "VNPAY",
//                Status = "Pending",
//                PaymentDate = DateTime.Now
//            };
//            db.Payments.Add(payment);
//            db.SaveChanges();

//            string vnp_Returnurl = ConfigurationManager.AppSettings["vnp_Returnurl"];
//            string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
//            string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
//            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];

//            VnPayLibrary vnpay = new VnPayLibrary();
//            vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
//            vnpay.AddRequestData("vnp_Command", "pay");
//            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
//            vnpay.AddRequestData("vnp_Amount", (order.TotalAmount * 100).ToString());
//            if (!string.IsNullOrEmpty(vnp_BankCode))
//            {
//                vnpay.AddRequestData("vnp_BankCode", vnp_BankCode);
//            }
//            vnpay.AddRequestData("vnp_CreateDate", order.CreatedDate?.ToString("yyyyMMddHHmmss"));
//            vnpay.AddRequestData("vnp_CurrCode", "VND");
//            vnpay.AddRequestData("vnp_IpAddr", Request.UserHostAddress);
//            vnpay.AddRequestData("vnp_Locale", vnp_Locale);
//            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang: {order.Id}");
//            vnpay.AddRequestData("vnp_OrderType", "other");
//            vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
//            vnpay.AddRequestData("vnp_TxnRef", order.Id.ToString());

//            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
//            log.Info($"VNPAY URL: {paymentUrl}");
//            return Redirect(paymentUrl);
//        }

//        // GET: VNPay/Return
//        public ActionResult Return()
//        {
//            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
//            VnPayLibrary vnpay = new VnPayLibrary();

//            foreach (string key in Request.QueryString.AllKeys)
//            {
//                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
//                {
//                    vnpay.AddResponseData(key, Request.QueryString[key]);
//                }
//            }

//            long orderId = Convert.ToInt64(vnpay.GetResponseData("vnp_TxnRef"));
//            long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
//            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
//            string vnp_SecureHash = vnpay.GetResponseData("vnp_SecureHash");

//            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

//            var order = db.Orders.Find(orderId);
//            if (order == null)
//            {
//                log.Warn($"Order not found: OrderId={orderId}");
//                TempData["Error"] = "Đơn hàng không tồn tại.";
//                return RedirectToAction("Index", "Home");
//            }

//            var payment = db.Payments.FirstOrDefault(p => p.OrderId == orderId && p.PaymentMethod == "VNPAY" && p.Status == "Pending");
//            if (payment == null)
//            {
//                log.Warn($"Payment not found for OrderId={orderId}");
//                TempData["Error"] = "Thông tin thanh toán không tồn tại.";
//                return RedirectToAction("Checkout", "Cart");
//            }

//            if (checkSignature)
//            {
//                if (vnp_ResponseCode == "00")
//                {
//                    payment.Status = "Paid";
//                    payment.PaymentDate = DateTime.Now;
//                    order.Status = "Paid";
//                    order.ModifiedDate = DateTime.Now;
//                    order.ModifiedBy = User.Identity.Name;
//                    if (!HttpContext.Items.ContainsKey("BuyNowItem"))
//                    {
//                        var cart = db.Carts.FirstOrDefault(c => c.UserId == order.UserId);
//                        if (cart != null)
//                        {
//                            db.CartDetails.RemoveRange(cart.CartDetails);
//                            db.Carts.Remove(cart);
//                        }
//                    }
//                    db.SaveChanges();
//                    log.Info($"VNPAY Payment Success: OrderId={orderId}, PaymentId={payment.Id}, VNPayTranId={vnpayTranId}");
//                    TempData["SuccessMessage"] = "Thanh toán VNPAY thành công! Cảm ơn bạn đã mua sắm.";
//                    return RedirectToAction("OrderConfirmation", "Cart", new { id = orderId });
//                }
//                else
//                {
//                    payment.Status = "Failed";
//                    payment.PaymentDate = DateTime.Now;
//                    order.Status = "Failed";
//                    order.ModifiedDate = DateTime.Now;
//                    order.ModifiedBy = User.Identity.Name;
//                    db.SaveChanges();
//                    log.Warn($"VNPAY Payment Failed: OrderId={orderId}, PaymentId={payment.Id}, ResponseCode={vnp_ResponseCode}");
//                    TempData["Error"] = $"Thanh toán VNPAY thất bại. Mã lỗi: {vnp_ResponseCode}";
//                    return RedirectToAction("Checkout", "Cart");
//                }
//            }

//            log.Warn($"VNPAY Invalid Signature: OrderId={orderId}, PaymentId={payment.Id}");
//            TempData["Error"] = "Chữ ký VNPAY không hợp lệ.";
//            return RedirectToAction("Checkout", "Cart");
//        }
//    }
//}