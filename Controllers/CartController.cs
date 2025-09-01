//using System;
//using System.Linq;
//using System.Web.Mvc;
//using Microsoft.AspNet.Identity;
//using Microsoft.AspNet.Identity.EntityFramework;
//using ProjectBanHang.Models;
//using System.Data.Entity;
//using System.Collections.Generic;
//using System.Net.Mail;
//using System.Net;
//using System.Net.Http;
//using Newtonsoft.Json;
//using System.Text;
//using System.Security.Cryptography;
//using System.Configuration;

//namespace ProjectBanHang.Controllers
//{
//    public class CartController : Controller
//    {
//        private readonly ProDBContext db = new ProDBContext();
//        private readonly UserManager<IdentityUser> _userManager;

//        public CartController()
//        {
//            _userManager = new UserManager<IdentityUser>(new UserStore<IdentityUser>(new IdentityDbContext()));
//        }

//        private const string partnerCode = "YOUR_PARTNER_CODE";
//        private const string accessKey = "YOUR_ACCESS_KEY";
//        private const string secretKey = "YOUR_SECRET_KEY";
//        private const string endpoint = "https://test-payment.momo.vn/v2/gateway/api/create";
//        private const string returnUrl = "https://yourdomain.com/Cart/ConfirmMoMoPayment";
//        private const string notifyUrl = "https://yourdomain.com/Cart/MoMoNotify";

//        // VNPAY Configuration
//        private readonly string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
//        private readonly string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
//        private readonly string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
//        private readonly string vnp_ReturnUrl = ConfigurationManager.AppSettings["vnp_ReturnUrl"];
//        private Cart GetCart()
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return null;
//            }

//            var userId = User.Identity.GetUserId();

//            var cart = db.Carts
//                .Include(c => c.CartDetails.Select(cd => cd.Product.ProductImages))
//                .Include(c => c.CartDetails.Select(cd => cd.Product.ProductVariants))
//                .FirstOrDefault(c => c.UserId == userId);

//            if (cart == null)
//            {
//                cart = new Cart
//                {
//                    UserId = userId,
//                    CreatedBy = User.Identity.Name,
//                    CreatedDate = DateTime.Now,
//                    ModifiedBy = User.Identity.Name,
//                    ModifiedDate = DateTime.Now,
//                    CartDetails = new List<CartDetail>()
//                };
//                db.Carts.Add(cart);
//                db.SaveChanges();
//            }

//            return cart;
//        }

//        [HttpPost]
//        public JsonResult AddToCart(int productId, string size, int quantity)
//        {
//            try
//            {
//                if (!User.Identity.IsAuthenticated)
//                {
//                    return Json(new { success = false, message = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng." });
//                }

//                var product = db.Products
//                    .Include(p => p.ProductImages)
//                    .Include(p => p.ProductVariants)
//                    .FirstOrDefault(p => p.Id == productId && p.IsActive);

//                if (product == null)
//                {
//                    return Json(new { success = false, message = "Sản phẩm không tồn tại." });
//                }

//                var variant = product.ProductVariants.FirstOrDefault(v => v.Size == size);
//                if (variant == null)
//                {
//                    return Json(new { success = false, message = "Kích thước không hợp lệ." });
//                }

//                if (variant.StockQuantity < quantity)
//                {
//                    return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho. Vui lòng giảm số lượng." });
//                }

//                var cart = GetCart();
//                if (cart == null)
//                {
//                    return Json(new { success = false, message = "Không thể tạo giỏ hàng." });
//                }

//                var cartItem = cart.CartDetails.FirstOrDefault(item => item.ProductId == productId && item.Size == size);
//                if (cartItem != null)
//                {
//                    var newQuantity = cartItem.Quantity + quantity;
//                    if (variant.StockQuantity < newQuantity)
//                    {
//                        return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho. Hiện tại bạn đã có {cartItem.Quantity} trong giỏ hàng." });
//                    }
//                    cartItem.Quantity = newQuantity;
//                }
//                else
//                {
//                    cart.CartDetails.Add(new CartDetail
//                    {
//                        ProductId = productId,
//                        Size = size,
//                        Quantity = quantity,
//                        CartId = cart.Id
//                    });
//                }

//                cart.ModifiedDate = DateTime.Now;
//                cart.ModifiedBy = User.Identity.Name;

//                db.SaveChanges();

//                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

//                return Json(new { success = true, message = "Đã thêm vào giỏ hàng!", cartItemCount = cartItemCount });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message });
//            }
//        }

//        public ActionResult Index()
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
//            }

//            var cart = GetCart();
//            if (cart == null)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            return View(cart);
//        }

//        public ActionResult RemoveFromCart(int cartDetailId)
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
//            }

//            var cart = GetCart();
//            if (cart == null)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            var itemToRemove = cart.CartDetails.FirstOrDefault(item => item.Id == cartDetailId);
//            if (itemToRemove != null)
//            {
//                db.CartDetails.Remove(itemToRemove);
//                cart.ModifiedDate = DateTime.Now;
//                cart.ModifiedBy = User.Identity.Name;
//                db.SaveChanges();
//            }

//            return RedirectToAction("Index");
//        }

//        public ActionResult ClearCart()
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
//            }

//            var cart = GetCart();
//            if (cart == null)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            try
//            {
//                db.CartDetails.RemoveRange(cart.CartDetails);
//                db.Carts.Remove(cart);
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//            catch (Exception ex)
//            {
//                ViewBag.Error = "Đã xảy ra lỗi khi xóa giỏ hàng: " + ex.Message;
//                return View("Index", cart);
//            }
//        }

//        [HttpPost]
//        public JsonResult UpdateQuantity(int cartDetailId, int change)
//        {
//            try
//            {
//                if (!User.Identity.IsAuthenticated)
//                {
//                    return Json(new { success = false, message = "Vui lòng đăng nhập để cập nhật giỏ hàng." });
//                }

//                var cart = GetCart();
//                if (cart == null)
//                {
//                    return Json(new { success = false, message = "Không tìm thấy giỏ hàng." });
//                }

//                var cartItem = cart.CartDetails.FirstOrDefault(item => item.Id == cartDetailId);
//                if (cartItem == null)
//                {
//                    return Json(new { success = false, message = "Sản phẩm không tồn tại trong giỏ hàng." });
//                }

//                var variant = db.ProductVariants.FirstOrDefault(v => v.ProductId == cartItem.ProductId && v.Size == cartItem.Size);
//                if (variant == null)
//                {
//                    return Json(new { success = false, message = "Kích thước không hợp lệ." });
//                }

//                var newQuantity = cartItem.Quantity + change;
//                if (newQuantity > variant.StockQuantity)
//                {
//                    return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {cartItem.Size} trong kho. Vui lòng giảm số lượng." });
//                }

//                cartItem.Quantity = newQuantity;

//                if (cartItem.Quantity <= 0)
//                {
//                    db.CartDetails.Remove(cartItem);
//                }

//                cart.ModifiedDate = DateTime.Now;
//                cart.ModifiedBy = User.Identity.Name;
//                db.SaveChanges();

//                decimal priceToUse;
//                if (variant != null && variant.VariantPrice.HasValue)
//                {
//                    priceToUse = variant.VariantPrice.Value;
//                }
//                else if (cartItem.Product.DiscountPrice.HasValue && cartItem.Product.DiscountPrice < cartItem.Product.Price)
//                {
//                    priceToUse = cartItem.Product.DiscountPrice.Value;
//                }
//                else
//                {
//                    priceToUse = cartItem.Product.Price;
//                }

//                decimal grandTotal = cart.CartDetails.Sum(item =>
//                {
//                    var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                    decimal itemPrice;
//                    if (itemVariant != null && itemVariant.VariantPrice.HasValue)
//                    {
//                        itemPrice = itemVariant.VariantPrice.Value;
//                    }
//                    else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//                    {
//                        itemPrice = item.Product.DiscountPrice.Value;
//                    }
//                    else
//                    {
//                        itemPrice = item.Product.Price;
//                    }
//                    return itemPrice * item.Quantity;
//                });

//                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

//                return Json(new
//                {
//                    success = true,
//                    newQuantity = cartItem.Quantity > 0 ? cartItem.Quantity : 0,
//                    price = priceToUse,
//                    grandTotal = grandTotal,
//                    cartItemCount = cartItemCount
//                });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message });
//            }
//        }

//        [HttpGet]
//        public JsonResult GetCartItemCount()
//        {
//            try
//            {
//                if (!User.Identity.IsAuthenticated)
//                {
//                    return Json(new { success = false, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
//                }

//                var cart = GetCart();
//                if (cart == null)
//                {
//                    return Json(new { success = false, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
//                }

//                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

//                return Json(new { success = true, cartItemCount = cartItemCount }, JsonRequestBehavior.AllowGet);
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
//            }
//        }

//        //public ActionResult Checkout()
//        //{
//        //    if (!User.Identity.IsAuthenticated)
//        //    {
//        //        return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
//        //    }

//        //    var cart = GetCart();
//        //    if (cart == null || !cart.CartDetails.Any())
//        //    {
//        //        return RedirectToAction("Index", "Home");
//        //    }

//        //    var userId = User.Identity.GetUserId();
//        //    var user = _userManager.FindById(userId);
//        //    var userEmail = user?.Email ?? string.Empty;

//        //    var model = new CheckoutViewModel
//        //    {
//        //        Cart = cart,
//        //        TotalAmount = cart.CartDetails.Sum(item =>
//        //        {
//        //            var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //            decimal itemPrice;
//        //            if (itemVariant != null && itemVariant.VariantPrice.HasValue)
//        //            {
//        //                itemPrice = itemVariant.VariantPrice.Value;
//        //            }
//        //            else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//        //            {
//        //                itemPrice = item.Product.DiscountPrice.Value;
//        //            }
//        //            else
//        //            {
//        //                itemPrice = item.Product.Price;
//        //            }
//        //            return itemPrice * item.Quantity;
//        //        }),
//        //        Email = userEmail
//        //    };

//        //    return View(model);
//        //}

//        //[HttpPost]
//        //[ValidateAntiForgeryToken]
//        //public ActionResult Checkout(CheckoutViewModel model)
//        //{
//        //    if (!User.Identity.IsAuthenticated)
//        //    {
//        //        return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
//        //    }

//        //    var cart = GetCart();
//        //    if (cart == null || !cart.CartDetails.Any())
//        //    {
//        //        return RedirectToAction("Index", "Home");
//        //    }

//        //    if (!ModelState.IsValid)
//        //    {
//        //        model.Cart = cart;
//        //        model.TotalAmount = cart.CartDetails.Sum(item =>
//        //        {
//        //            var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //            decimal itemPrice;
//        //            if (itemVariant != null && itemVariant.VariantPrice.HasValue)
//        //            {
//        //                itemPrice = itemVariant.VariantPrice.Value;
//        //            }
//        //            else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//        //            {
//        //                itemPrice = item.Product.DiscountPrice.Value;
//        //            }
//        //            else
//        //            {
//        //                itemPrice = item.Product.Price;
//        //            }
//        //            return itemPrice * item.Quantity;
//        //        });
//        //        return View(model);
//        //    }

//        //    try
//        //    {
//        //        foreach (var item in cart.CartDetails)
//        //        {
//        //            var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //            if (variant == null || variant.StockQuantity < item.Quantity)
//        //            {
//        //                ModelState.AddModelError("", $"Sản phẩm {item.Product.Title} (Size: {item.Size}) chỉ còn {variant?.StockQuantity ?? 0} trong kho. Vui lòng điều chỉnh số lượng.");
//        //                model.Cart = cart;
//        //                model.TotalAmount = cart.CartDetails.Sum(i =>
//        //                {
//        //                    var v = i.Product.ProductVariants.FirstOrDefault(v => v.Size == i.Size);
//        //                    decimal p;
//        //                    if (v != null && v.VariantPrice.HasValue) p = v.VariantPrice.Value;
//        //                    else if (i.Product.DiscountPrice.HasValue && i.Product.DiscountPrice < i.Product.Price) p = i.Product.DiscountPrice.Value;
//        //                    else p = i.Product.Price;
//        //                    return p * i.Quantity;
//        //                });
//        //                return View(model);
//        //            }
//        //        }

//        //        // Log giá trị model.Email để kiểm tra
//        //        System.Diagnostics.Debug.WriteLine($"model.Email received: {model.Email}");

//        //        var order = new Order
//        //        {
//        //            CustomerId = cart.UserId,
//        //            CustomerName = model.FullName,
//        //            Phone = model.PhoneNumber,
//        //            Address = model.Address,
//        //            Email = model.Email, // Đảm bảo gán email từ form
//        //            TotalAmount = model.TotalAmount,
//        //            Quantity = cart.CartDetails.Sum(item => item.Quantity),
//        //            TypePayment = model.PaymentMethod,
//        //            Status = "Pending",
//        //            CreatedDate = DateTime.Now,
//        //            CreatedBy = User.Identity.Name
//        //        };

//        //        // Log giá trị order.Email sau khi gán
//        //        System.Diagnostics.Debug.WriteLine($"order.Email assigned: {order.Email}");

//        //        db.Orders.Add(order);
//        //        db.SaveChanges();

//        //        if (model.PaymentMethod == "MoMo")
//        //        {
//        //            var paymentUrl = CreateMoMoPayment(order);
//        //            if (!string.IsNullOrEmpty(paymentUrl))
//        //            {
//        //                return Redirect(paymentUrl);
//        //            }
//        //            else
//        //            {
//        //                ModelState.AddModelError("", "Không thể tạo link thanh toán MoMo. Vui lòng thử lại sau.");
//        //                model.Cart = cart;
//        //                model.TotalAmount = cart.CartDetails.Sum(item =>
//        //                {
//        //                    var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //                    decimal itemPrice;
//        //                    if (itemVariant != null && itemVariant.VariantPrice.HasValue)
//        //                    {
//        //                        itemPrice = itemVariant.VariantPrice.Value;
//        //                    }
//        //                    else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//        //                    {
//        //                        itemPrice = item.Product.DiscountPrice.Value;
//        //                    }
//        //                    else
//        //                    {
//        //                        itemPrice = item.Product.Price;
//        //                    }
//        //                    return itemPrice * item.Quantity;
//        //                });
//        //                return View(model);
//        //            }
//        //        }

//        //        foreach (var item in cart.CartDetails)
//        //        {
//        //            var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //            decimal priceToUse;
//        //            if (variant != null && variant.VariantPrice.HasValue)
//        //            {
//        //                priceToUse = variant.VariantPrice.Value;
//        //            }
//        //            else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//        //            {
//        //                priceToUse = item.Product.DiscountPrice.Value;
//        //            }
//        //            else
//        //            {
//        //                priceToUse = item.Product.Price;
//        //            }

//        //            db.OrderDetails.Add(new OrderDetail
//        //            {
//        //                OrderId = order.Id,
//        //                ProductId = item.ProductId,
//        //                Price = priceToUse,
//        //                Quantity = item.Quantity
//        //            });

//        //            if (variant != null)
//        //            {
//        //                variant.StockQuantity -= item.Quantity;
//        //            }
//        //        }

//        //        var payment = new Payment
//        //        {
//        //            OrderId = order.Id,
//        //            Amount = order.TotalAmount,
//        //            PaymentMethod = order.TypePayment,
//        //            Status = "Completed",
//        //            PaymentDate = DateTime.Now
//        //        };
//        //        db.Payments.Add(payment);

//        //        db.CartDetails.RemoveRange(cart.CartDetails);
//        //        db.Carts.Remove(cart);

//        //        db.SaveChanges();

//        //        SendOrderConfirmationEmail(order);

//        //        TempData["SuccessMessage"] = "Đơn hàng của bạn đã được đặt thành công! Một email xác nhận đã được gửi.";
//        //        return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        ModelState.AddModelError("", "Đã xảy ra lỗi khi xử lý đơn hàng: " + ex.Message);
//        //        model.Cart = cart;
//        //        model.TotalAmount = cart.CartDetails.Sum(item =>
//        //        {
//        //            var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//        //            decimal itemPrice;
//        //            if (itemVariant != null && itemVariant.VariantPrice.HasValue)
//        //            {
//        //                itemPrice = itemVariant.VariantPrice.Value;
//        //            }
//        //            else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
//        //            {
//        //                itemPrice = item.Product.DiscountPrice.Value;
//        //            }
//        //            else
//        //            {
//        //                itemPrice = item.Product.Price;
//        //            }
//        //            return itemPrice * item.Quantity;
//        //        });
//        //        return View(model);
//        //    }
//        //}

//        public class BuyNowItem
//        {
//            public int ProductId { get; set; }
//            public string Size { get; set; }
//            public int Quantity { get; set; }
//        }

//        [HttpPost]
//        public ActionResult BuyNow(int productId, string size, int quantity = 1)
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
//            }

//            try
//            {
//                var product = db.Products
//                    .Include(p => p.ProductImages)
//                    .Include(p => p.ProductVariants)
//                    .FirstOrDefault(p => p.Id == productId && p.IsActive);

//                if (product == null)
//                {
//                    TempData["Error"] = "Sản phẩm không tồn tại.";
//                    return RedirectToAction("Details", "Product", new { id = productId });
//                }

//                var variant = product.ProductVariants.FirstOrDefault(v => v.Size == size);
//                if (variant == null)
//                {
//                    TempData["Error"] = "Kích thước không hợp lệ.";
//                    return RedirectToAction("Details", "Product", new { id = productId });
//                }

//                if (variant.StockQuantity < quantity)
//                {
//                    TempData["Error"] = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho.";
//                    return RedirectToAction("Details", "Product", new { id = productId });
//                }

//                // Lưu thông tin sản phẩm vào TempData để sử dụng trong Checkout
//                TempData["BuyNowItem"] = new BuyNowItem
//                {
//                    ProductId = productId,
//                    Size = size,
//                    Quantity = quantity
//                };

//                // Chuyển hướng đến trang Checkout
//                return RedirectToAction("Checkout");
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = $"Đã xảy ra lỗi khi xử lý: {ex.Message}";
//                return RedirectToAction("Details", "Product", new { id = productId });
//            }
//        }

//        [HttpGet]
//        public ActionResult Checkout()
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
//            }

//            var userId = User.Identity.GetUserId();
//            var user = _userManager.FindById(userId);
//            var userEmail = user?.Email ?? string.Empty;

//            var model = new CheckoutViewModel
//            {
//                Email = userEmail
//            };

//            // Kiểm tra xem có BuyNowItem từ MUA NGAY không
//            if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
//            {
//                var product = db.Products
//                    .Include(p => p.ProductImages)
//                    .Include(p => p.ProductVariants)
//                    .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

//                if (product != null)
//                {
//                    var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
//                    if (variant != null && variant.StockQuantity >= buyNowItem.Quantity)
//                    {
//                        var priceToUse = variant.VariantPrice ??
//                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

//                        model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
//                        {
//                            new CheckoutViewModel.BuyNowItemViewModel
//                            {
//                                ProductId = product.Id,
//                                ProductTitle = product.Title,
//                                Size = buyNowItem.Size,
//                                Quantity = buyNowItem.Quantity,
//                                Price = priceToUse,
//                                ProductImages = product.ProductImages.ToList()
//                            }
//                        };
//                        model.TotalAmount = buyNowItem.Quantity * priceToUse;
//                    }
//                }
//                // Lưu lại BuyNowItem vào TempData để sử dụng trong POST
//                TempData["BuyNowItem"] = buyNowItem;
//            }
//            else
//            {
//                // Lấy từ giỏ hàng
//                var cart = GetCart();
//                if (cart == null || !cart.CartDetails.Any())
//                {
//                    TempData["Error"] = "Giỏ hàng của bạn trống.";
//                    return RedirectToAction("Index", "Home");
//                }
//                model.Cart = cart;
//                model.TotalAmount = cart.CartDetails.Sum(item =>
//                {
//                    var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                    decimal itemPrice = itemVariant?.VariantPrice ??
//                                       (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
//                    return itemPrice * item.Quantity;
//                });
//            }

//            return View(model);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult Checkout(CheckoutViewModel model)
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
//            }

//            if (!ModelState.IsValid)
//            {
//                if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
//                {
//                    var product = db.Products
//                        .Include(p => p.ProductImages)
//                        .Include(p => p.ProductVariants)
//                        .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

//                    if (product != null)
//                    {
//                        var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
//                        if (variant != null)
//                        {
//                            var priceToUse = variant.VariantPrice ??
//                                             (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

//                            model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
//                            {
//                                new CheckoutViewModel.BuyNowItemViewModel
//                                {
//                                    ProductId = product.Id,
//                                    ProductTitle = product.Title,
//                                    Size = buyNowItem.Size,
//                                    Quantity = buyNowItem.Quantity,
//                                    Price = priceToUse,
//                                    ProductImages = product.ProductImages.ToList()
//                                }
//                            };
//                            model.TotalAmount = buyNowItem.Quantity * priceToUse;
//                        }
//                    }
//                    TempData["BuyNowItem"] = buyNowItem;
//                }
//                else
//                {
//                    model.Cart = GetCart();
//                    if (model.Cart != null)
//                    {
//                        model.TotalAmount = model.Cart.CartDetails.Sum(item =>
//                        {
//                            var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                            decimal itemPrice = itemVariant?.VariantPrice ??
//                                               (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
//                            return itemPrice * item.Quantity;
//                        });
//                    }
//                }
//                return View(model);
//            }

//            using (var transaction = db.Database.BeginTransaction())
//            {
//                try
//                {
//                    var orderItems = new List<OrderDetail>();
//                    decimal totalAmount = 0;
//                    int totalQuantity = 0;

//                    if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
//                    {
//                        var product = db.Products
//                            .Include(p => p.ProductVariants)
//                            .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

//                        if (product == null)
//                        {
//                            throw new Exception("Sản phẩm không tồn tại.");
//                        }

//                        var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
//                        if (variant == null || variant.StockQuantity < buyNowItem.Quantity)
//                        {
//                            ModelState.AddModelError("", $"Sản phẩm {product.Title} (Size: {buyNowItem.Size}) chỉ còn {variant?.StockQuantity ?? 0} trong kho.");
//                            model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
//                            {
//                                new CheckoutViewModel.BuyNowItemViewModel
//                                {
//                                    ProductId = product.Id,
//                                    ProductTitle = product.Title,
//                                    Size = buyNowItem.Size,
//                                    Quantity = buyNowItem.Quantity,
//                                    Price = variant?.VariantPrice ?? (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price,
//                                    ProductImages = product.ProductImages.ToList()
//                                }
//                            };
//                            model.TotalAmount = buyNowItem.Quantity * (variant?.VariantPrice ?? (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price);
//                            TempData["BuyNowItem"] = buyNowItem;
//                            return View(model);
//                        }

//                        var priceToUse = variant.VariantPrice ??
//                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

//                        orderItems.Add(new OrderDetail
//                        {
//                            ProductId = product.Id,
//                            Price = priceToUse,
//                            Quantity = buyNowItem.Quantity
//                        });

//                        totalAmount = buyNowItem.Quantity * priceToUse;
//                        totalQuantity = buyNowItem.Quantity;

//                        variant.StockQuantity -= buyNowItem.Quantity;
//                    }
//                    else
//                    {
//                        var cart = GetCart();
//                        if (cart == null || !cart.CartDetails.Any())
//                        {
//                            TempData["Error"] = "Giỏ hàng của bạn trống.";
//                            return RedirectToAction("Index", "Home");
//                        }

//                        foreach (var item in cart.CartDetails)
//                        {
//                            var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                            if (variant == null || variant.StockQuantity < item.Quantity)
//                            {
//                                ModelState.AddModelError("", $"Sản phẩm {item.Product.Title} (Size: {item.Size}) chỉ còn {variant?.StockQuantity ?? 0} trong kho.");
//                                model.Cart = cart;
//                                model.TotalAmount = cart.CartDetails.Sum(i =>
//                                {
//                                    var v = i.Product.ProductVariants.FirstOrDefault(v => v.Size == i.Size);
//                                    decimal p = v?.VariantPrice ??
//                                                (i.Product.DiscountPrice < i.Product.Price ? i.Product.DiscountPrice : i.Product.Price) ?? i.Product.Price;
//                                    return p * i.Quantity;
//                                });
//                                return View(model);
//                            }

//                            var priceToUse = variant.VariantPrice ??
//                                             (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;

//                            orderItems.Add(new OrderDetail
//                            {
//                                ProductId = item.ProductId,
//                                Price = priceToUse,
//                                Quantity = item.Quantity
//                            });

//                            totalAmount += item.Quantity * priceToUse;
//                            totalQuantity += item.Quantity;

//                            variant.StockQuantity -= item.Quantity;
//                        }
//                    }

//                    var order = new Order
//                    {
//                        CustomerId = User.Identity.GetUserId(),
//                        CustomerName = model.FullName,
//                        Phone = model.PhoneNumber,
//                        Address = model.Address,
//                        Email = model.Email,
//                        TotalAmount = totalAmount,
//                        Quantity = totalQuantity,
//                        TypePayment = model.PaymentMethod,
//                        Status = "Pending",
//                        CreatedDate = DateTime.Now,
//                        CreatedBy = User.Identity.Name
//                    };

//                    db.Orders.Add(order);
//                    db.SaveChanges();

//                    foreach (var item in orderItems)
//                    {
//                        item.OrderId = order.Id;
//                        db.OrderDetails.Add(item);
//                    }

//                    if (model.PaymentMethod == "MoMo")
//                    {
//                        var paymentUrl = CreateMoMoPayment(order);
//                        if (!string.IsNullOrEmpty(paymentUrl))
//                        {
//                            transaction.Commit();
//                            return Redirect(paymentUrl);
//                        }
//                        else
//                        {
//                            transaction.Rollback();
//                            ModelState.AddModelError("", "Không thể tạo link thanh toán MoMo. Vui lòng thử lại sau.");
//                            if (TempData["BuyNowItem"] is BuyNowItem buyNow)
//                            {
//                                var product = db.Products
//                                    .Include(p => p.ProductImages)
//                                    .Include(p => p.ProductVariants)
//                                    .FirstOrDefault(p => p.Id == buyNow.ProductId && p.IsActive);

//                                if (product != null)
//                                {
//                                    var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNow.Size);
//                                    if (variant != null)
//                                    {
//                                        var priceToUse = variant.VariantPrice ??
//                                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

//                                        model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
//                                        {
//                                            new CheckoutViewModel.BuyNowItemViewModel
//                                            {
//                                                ProductId = product.Id,
//                                                ProductTitle = product.Title,
//                                                Size = buyNow.Size,
//                                                Quantity = buyNow.Quantity,
//                                                Price = priceToUse,
//                                                ProductImages = product.ProductImages.ToList()
//                                            }
//                                        };
//                                        model.TotalAmount = buyNow.Quantity * priceToUse;
//                                    }
//                                }
//                                TempData["BuyNowItem"] = buyNow;
//                            }
//                            else
//                            {
//                                model.Cart = GetCart();
//                                if (model.Cart != null)
//                                {
//                                    model.TotalAmount = model.Cart.CartDetails.Sum(item =>
//                                    {
//                                        var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                                        decimal itemPrice = itemVariant?.VariantPrice ??
//                                                           (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
//                                        return itemPrice * item.Quantity;
//                                    });
//                                }
//                            }
//                            return View(model);
//                        }
//                    }

//                    var payment = new Payment
//                    {
//                        OrderId = order.Id,
//                        Amount = order.TotalAmount,
//                        PaymentMethod = order.TypePayment,
//                        Status = "Completed",
//                        PaymentDate = DateTime.Now
//                    };
//                    db.Payments.Add(payment);

//                    // Nếu đặt hàng từ giỏ hàng, xóa giỏ hàng
//                    if (!(TempData["BuyNowItem"] is BuyNowItem))
//                    {
//                        var cart = GetCart();
//                        if (cart != null)
//                        {
//                            db.CartDetails.RemoveRange(cart.CartDetails);
//                            db.Carts.Remove(cart);
//                        }
//                    }

//                    db.SaveChanges();
//                    transaction.Commit();

//                    SendOrderConfirmationEmail(order);

//                    TempData["SuccessMessage"] = "Đơn hàng của bạn đã được đặt thành công! Một email xác nhận đã được gửi.";
//                    return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
//                }
//                catch (Exception ex)
//                {
//                    transaction.Rollback();
//                    ModelState.AddModelError("", $"Đã xảy ra lỗi khi xử lý đơn hàng: {ex.Message}");
//                    if (TempData["BuyNowItem"] is BuyNowItem buyNow)
//                    {
//                        var product = db.Products
//                            .Include(p => p.ProductImages)
//                            .Include(p => p.ProductVariants)
//                            .FirstOrDefault(p => p.Id == buyNow.ProductId && p.IsActive);

//                        if (product != null)
//                        {
//                            var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNow.Size);
//                            if (variant != null)
//                            {
//                                var priceToUse = variant.VariantPrice ??
//                                                 (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

//                                model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
//                                {
//                                    new CheckoutViewModel.BuyNowItemViewModel
//                                    {
//                                        ProductId = product.Id,
//                                        ProductTitle = product.Title,
//                                        Size = buyNow.Size,
//                                        Quantity = buyNow.Quantity,
//                                        Price = priceToUse,
//                                        ProductImages = product.ProductImages.ToList()
//                                    }
//                                };
//                                model.TotalAmount = buyNow.Quantity * priceToUse;
//                            }
//                        }
//                        TempData["BuyNowItem"] = buyNow;
//                    }
//                    else
//                    {
//                        model.Cart = GetCart();
//                        if (model.Cart != null)
//                        {
//                            model.TotalAmount = model.Cart.CartDetails.Sum(item =>
//                            {
//                                var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
//                                decimal itemPrice = itemVariant?.VariantPrice ??
//                                                   (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
//                                return itemPrice * item.Quantity;
//                            });
//                        }
//                    }
//                    return View(model);
//                }
//            }
//        }
//        private string CreateMoMoPayment(Order order)
//        {
//            try
//            {
//                var orderId = $"ORDER_{order.Id}_{DateTime.Now.Ticks}";
//                var requestId = Guid.NewGuid().ToString();
//                var amount = order.TotalAmount.ToString("0");

//                var rawData = $"accessKey={accessKey}&amount={amount}&extraData=&ipnUrl={notifyUrl}&orderId={orderId}&orderInfo=Thanh toan don hang #{order.Id}&partnerCode={partnerCode}&redirectUrl={returnUrl}&requestId={requestId}&requestType=captureWallet";

//                var signature = HmacSha256(secretKey, rawData);

//                var requestBody = new
//                {
//                    partnerCode = partnerCode,
//                    partnerName = "ProjectBanHang",
//                    storeId = "ProjectBanHangStore",
//                    requestId = requestId,
//                    amount = amount,
//                    orderId = orderId,
//                    orderInfo = $"Thanh toan don hang #{order.Id}",
//                    redirectUrl = returnUrl,
//                    ipnUrl = notifyUrl,
//                    extraData = "",
//                    requestType = "captureWallet",
//                    signature = signature,
//                    lang = "vi"
//                };

//                using (var client = new HttpClient())
//                {
//                    var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
//                    var response = client.PostAsync(endpoint, content).Result;
//                    if (response.IsSuccessStatusCode)
//                    {
//                        var responseContent = response.Content.ReadAsStringAsync().Result;
//                        var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
//                        return responseData.payUrl;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error creating MoMo payment: {ex.Message}");
//            }
//            return null;
//        }

//        private string HmacSha256(string key, string data)
//        {
//            var keyBytes = Encoding.UTF8.GetBytes(key);
//            var dataBytes = Encoding.UTF8.GetBytes(data);
//            using (var hmac = new HMACSHA256(keyBytes))
//            {
//                var hash = hmac.ComputeHash(dataBytes);
//                return BitConverter.ToString(hash).Replace("-", "").ToLower();
//            }
//        }

//        public ActionResult ConfirmMoMoPayment()
//        {
//            var resultCode = Request.QueryString["resultCode"];
//            var orderIdStr = Request.QueryString["orderId"];
//            var message = Request.QueryString["message"];

//            if (resultCode == "0")
//            {
//                var orderIdParts = orderIdStr.Split('_');
//                if (orderIdParts.Length >= 2 && int.TryParse(orderIdParts[1], out int orderId))
//                {
//                    var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
//                    if (order != null)
//                    {
//                        order.Status = "Confirmed";
//                        var payment = db.Payments.FirstOrDefault(p => p.OrderId == orderId);
//                        if (payment != null)
//                        {
//                            payment.Status = "Completed";
//                            payment.PaymentDate = DateTime.Now;
//                        }

//                        var cart = GetCart();
//                        if (cart != null)
//                        {
//                            db.CartDetails.RemoveRange(cart.CartDetails);
//                            db.Carts.Remove(cart);
//                        }

//                        db.SaveChanges();

//                        SendOrderConfirmationEmail(order);

//                        TempData["SuccessMessage"] = "Đơn hàng của bạn đã được thanh toán thành công qua MoMo! Một email xác nhận đã được gửi.";
//                        return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
//                    }
//                }
//            }

//            TempData["Error"] = $"Thanh toán qua MoMo thất bại: {message}";
//            return RedirectToAction("Checkout");
//        }

//        [HttpPost]
//        public ActionResult MoMoNotify()
//        {
//            return new HttpStatusCodeResult(200);
//        }

//        public ActionResult OrderConfirmation(int orderId)
//        {
//            if (!User.Identity.IsAuthenticated)
//            {
//                return RedirectToAction("Login", "Account");
//            }

//            var userId = User.Identity.GetUserId();

//            var order = db.Orders
//                .Include(o => o.OrderDetails.Select(od => od.Product.ProductImages))
//                .Include(o => o.OrderDetails.Select(od => od.Product.ProductVariants))
//                .FirstOrDefault(o => o.Id == orderId && o.CustomerId == userId);

//            if (order == null)
//            {
//                return HttpNotFound();
//            }

//            if (TempData["SuccessMessage"] != null)
//            {
//                ViewBag.SuccessMessage = TempData["SuccessMessage"];
//            }
//            if (TempData["EmailError"] != null)
//            {
//                ViewBag.EmailError = TempData["EmailError"];
//            }

//            return View(order);
//        }

//        [Authorize]
//        public ActionResult OrderHistory()
//        {
//            var userId = User.Identity.GetUserId();
//            var orders = db.Orders
//                .Where(o => o.CustomerId == userId)
//                .OrderByDescending(o => o.CreatedDate)
//                .ToList();

//            return View(orders);
//        }

//        private void SendOrderConfirmationEmail(Order order)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(order.Email))
//                {
//                    TempData["EmailError"] = "Email khách hàng không hợp lệ. Không thể gửi email xác nhận.";
//                    System.Diagnostics.Debug.WriteLine("Error sending email: Customer email is empty or null.");
//                    return;
//                }

//                System.Diagnostics.Debug.WriteLine($"Sending email to: {order.Email}");

//                var smtpClient = new SmtpClient("smtp.gmail.com")
//                {
//                    Port = 587,
//                    Credentials = new NetworkCredential("proby949@gmail.com", "cwsq oyoa aamj dvsp"),
//                    EnableSsl = true,
//                };

//                var mailMessage = new MailMessage
//                {
//                    From = new MailAddress("proby949@gmail.com", "Hệ thống bán hàng"),
//                    Subject = $"Xác nhận đơn hàng #{order.Id}",
//                    Body = $@"<h2>Xác nhận đơn hàng</h2>
//                            <p>Cảm ơn bạn đã đặt hàng! Dưới đây là thông tin đơn hàng của bạn:</p>
//                            <p><strong>Mã đơn hàng:</strong> {order.Id}</p>
//                            <p><strong>Ngày đặt hàng:</strong> {order.CreatedDate?.ToString("dd/MM/yyyy HH:mm")}</p>
//                            <p><strong>Họ và tên:</strong> {order.CustomerName}</p>
//                            <p><strong>Địa chỉ giao hàng:</strong> {order.Address}</p>
//                            <p><strong>Số điện thoại:</strong> {order.Phone}</p>
//                            <p><strong>Phương thức thanh toán:</strong> {order.TypePayment}</p>
//                            <h3>Chi tiết đơn hàng:</h3>
//                            <ul>
//                            {string.Join("", order.OrderDetails.Select(item =>
//                                $"<li>{item.Product.Title} (Số lượng: {item.Quantity}) - {item.Price.ToString("N0")}đ</li>"))}
//                            </ul>
//                            <p><strong>Tổng cộng:</strong> {order.TotalAmount.ToString("N0")}đ</p>",
//                    IsBodyHtml = true,
//                };

//                // Gửi đến khách hàng
//                mailMessage.To.Add(order.Email);

//                // Gửi bản sao đến admin (tùy chọn, tạm thời tắt để kiểm tra)
//                mailMessage.CC.Add("proby949@gmail.com");

//                smtpClient.Send(mailMessage);

//                System.Diagnostics.Debug.WriteLine($"Email sent successfully to: {order.Email}");
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error sending email to {order.Email}: {ex.Message}");
//                TempData["EmailError"] = $"Không thể gửi email xác nhận đến {order.Email}. Lỗi: {ex.Message}. Vui lòng liên hệ hỗ trợ.";
//            }
//        }


//    }
//}
using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ProjectBanHang.Models;
using System.Data.Entity;
using System.Collections.Generic;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Security.Cryptography;
using System.Configuration;
using System.Web;

namespace ProjectBanHang.Controllers
{
    public class CartController : Controller
    {
        private readonly ProDBContext db = new ProDBContext();
        private readonly UserManager<IdentityUser> _userManager;

        public CartController()
        {
            _userManager = new UserManager<IdentityUser>(new UserStore<IdentityUser>(new IdentityDbContext()));
        }

        // VNPAY Configuration
        private readonly string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
        private readonly string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
        private readonly string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
        private readonly string vnp_ReturnUrl = ConfigurationManager.AppSettings["vnp_ReturnUrl"];

        private Cart GetCart()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return null;
            }

            var userId = User.Identity.GetUserId();

            var cart = db.Carts
                .Include(c => c.CartDetails.Select(cd => cd.Product.ProductImages))
                .Include(c => c.CartDetails.Select(cd => cd.Product.ProductVariants))
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedBy = User.Identity.Name,
                    CreatedDate = DateTime.Now,
                    ModifiedBy = User.Identity.Name,
                    ModifiedDate = DateTime.Now,
                    CartDetails = new List<CartDetail>()
                };
                db.Carts.Add(cart);
                db.SaveChanges();
            }

            return cart;
        }

        [HttpPost]
        public JsonResult AddToCart(int productId, string size, int quantity)
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng." });
                }

                var product = db.Products
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .FirstOrDefault(p => p.Id == productId && p.IsActive);

                if (product == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại." });
                }

                var variant = product.ProductVariants.FirstOrDefault(v => v.Size == size);
                if (variant == null)
                {
                    return Json(new { success = false, message = "Kích thước không hợp lệ." });
                }

                if (variant.StockQuantity < quantity)
                {
                    return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho. Vui lòng giảm số lượng." });
                }

                var cart = GetCart();
                if (cart == null)
                {
                    return Json(new { success = false, message = "Không thể tạo giỏ hàng." });
                }

                var cartItem = cart.CartDetails.FirstOrDefault(item => item.ProductId == productId && item.Size == size);
                if (cartItem != null)
                {
                    var newQuantity = cartItem.Quantity + quantity;
                    if (variant.StockQuantity < newQuantity)
                    {
                        return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho. Hiện tại bạn đã có {cartItem.Quantity} trong giỏ hàng." });
                    }
                    cartItem.Quantity = newQuantity;
                }
                else
                {
                    cart.CartDetails.Add(new CartDetail
                    {
                        ProductId = productId,
                        Size = size,
                        Quantity = quantity,
                        CartId = cart.Id
                    });
                }

                cart.ModifiedDate = DateTime.Now;
                cart.ModifiedBy = User.Identity.Name;

                db.SaveChanges();

                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

                return Json(new { success = true, message = "Đã thêm vào giỏ hàng!", cartItemCount = cartItemCount });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message });
            }
        }

        public ActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
            }

            var cart = GetCart();
            if (cart == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(cart);
        }

        public ActionResult RemoveFromCart(int cartDetailId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
            }

            var cart = GetCart();
            if (cart == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var itemToRemove = cart.CartDetails.FirstOrDefault(item => item.Id == cartDetailId);
            if (itemToRemove != null)
            {
                db.CartDetails.Remove(itemToRemove);
                cart.ModifiedDate = DateTime.Now;
                cart.ModifiedBy = User.Identity.Name;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public ActionResult ClearCart()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
            }

            var cart = GetCart();
            if (cart == null)
            {
                return RedirectToAction("Index", "Home");
            }

            try
            {
                db.CartDetails.RemoveRange(cart.CartDetails);
                db.Carts.Remove(cart);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Đã xảy ra lỗi khi xóa giỏ hàng: " + ex.Message;
                return View("Index", cart);
            }
        }

        [HttpPost]
        public JsonResult UpdateQuantity(int cartDetailId, int change)
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập để cập nhật giỏ hàng." });
                }

                var cart = GetCart();
                if (cart == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy giỏ hàng." });
                }

                var cartItem = cart.CartDetails.FirstOrDefault(item => item.Id == cartDetailId);
                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại trong giỏ hàng." });
                }

                var variant = db.ProductVariants.FirstOrDefault(v => v.ProductId == cartItem.ProductId && v.Size == cartItem.Size);
                if (variant == null)
                {
                    return Json(new { success = false, message = "Kích thước không hợp lệ." });
                }

                var newQuantity = cartItem.Quantity + change;
                if (newQuantity > variant.StockQuantity)
                {
                    return Json(new { success = false, message = $"Sản phẩm chỉ còn {variant.StockQuantity} {cartItem.Size} trong kho. Vui lòng giảm số lượng." });
                }

                cartItem.Quantity = newQuantity;

                if (cartItem.Quantity <= 0)
                {
                    db.CartDetails.Remove(cartItem);
                }

                cart.ModifiedDate = DateTime.Now;
                cart.ModifiedBy = User.Identity.Name;
                db.SaveChanges();

                decimal priceToUse;
                if (variant != null && variant.VariantPrice.HasValue)
                {
                    priceToUse = variant.VariantPrice.Value;
                }
                else if (cartItem.Product.DiscountPrice.HasValue && cartItem.Product.DiscountPrice < cartItem.Product.Price)
                {
                    priceToUse = cartItem.Product.DiscountPrice.Value;
                }
                else
                {
                    priceToUse = cartItem.Product.Price;
                }

                decimal grandTotal = cart.CartDetails.Sum(item =>
                {
                    var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                    decimal itemPrice;
                    if (itemVariant != null && itemVariant.VariantPrice.HasValue)
                    {
                        itemPrice = itemVariant.VariantPrice.Value;
                    }
                    else if (item.Product.DiscountPrice.HasValue && item.Product.DiscountPrice < item.Product.Price)
                    {
                        itemPrice = item.Product.DiscountPrice.Value;
                    }
                    else
                    {
                        itemPrice = item.Product.Price;
                    }
                    return itemPrice * item.Quantity;
                });

                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

                return Json(new
                {
                    success = true,
                    newQuantity = cartItem.Quantity > 0 ? cartItem.Quantity : 0,
                    price = priceToUse,
                    grandTotal = grandTotal,
                    cartItemCount = cartItemCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetCartItemCount()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return Json(new { success = false, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
                }

                var cart = GetCart();
                if (cart == null)
                {
                    return Json(new { success = false, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
                }

                var cartItemCount = cart.CartDetails.Sum(item => item.Quantity);

                return Json(new { success = true, cartItemCount = cartItemCount }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message, cartItemCount = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        public class BuyNowItem
        {
            public int ProductId { get; set; }
            public string Size { get; set; }
            public int Quantity { get; set; }
        }

        [HttpPost]
        public ActionResult BuyNow(int productId, string size, int quantity = 1)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
            }

            try
            {
                var product = db.Products
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .FirstOrDefault(p => p.Id == productId && p.IsActive);

                if (product == null)
                {
                    TempData["Error"] = "Sản phẩm không tồn tại.";
                    return RedirectToAction("Details", "Product", new { id = productId });
                }

                var variant = product.ProductVariants.FirstOrDefault(v => v.Size == size);
                if (variant == null)
                {
                    TempData["Error"] = "Kích thước không hợp lệ.";
                    return RedirectToAction("Details", "Product", new { id = productId });
                }

                if (variant.StockQuantity < quantity)
                {
                    TempData["Error"] = $"Sản phẩm chỉ còn {variant.StockQuantity} {size} trong kho.";
                    return RedirectToAction("Details", "Product", new { id = productId });
                }

                TempData["BuyNowItem"] = new BuyNowItem
                {
                    ProductId = productId,
                    Size = size,
                    Quantity = quantity
                };

                return RedirectToAction("Checkout");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Đã xảy ra lỗi khi xử lý: {ex.Message}";
                return RedirectToAction("Details", "Product", new { id = productId });
            }
        }

        [HttpGet]
        public ActionResult Checkout()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
            }

            var userId = User.Identity.GetUserId();
            var user = _userManager.FindById(userId);
            var userEmail = user?.Email ?? string.Empty;

            var model = new CheckoutViewModel
            {
                Email = userEmail
            };

            if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
            {
                var product = db.Products
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

                if (product != null)
                {
                    var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
                    if (variant != null && variant.StockQuantity >= buyNowItem.Quantity)
                    {
                        var priceToUse = variant.VariantPrice ??
                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

                        model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
                        {
                            new CheckoutViewModel.BuyNowItemViewModel
                            {
                                ProductId = product.Id,
                                ProductTitle = product.Title,
                                Size = buyNowItem.Size,
                                Quantity = buyNowItem.Quantity,
                                Price = priceToUse,
                                ProductImages = product.ProductImages.ToList()
                            }
                        };
                        model.TotalAmount = buyNowItem.Quantity * priceToUse;
                    }
                }
                TempData["BuyNowItem"] = buyNowItem;
            }
            else
            {
                var cart = GetCart();
                if (cart == null || !cart.CartDetails.Any())
                {
                    TempData["Error"] = "Giỏ hàng của bạn trống.";
                    return RedirectToAction("Index", "Home");
                }
                model.Cart = cart;
                model.TotalAmount = cart.CartDetails.Sum(item =>
                {
                    var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                    decimal itemPrice = itemVariant?.VariantPrice ??
                                       (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
                    return itemPrice * item.Quantity;
                });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutViewModel model)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "Cart") });
            }

            if (!ModelState.IsValid)
            {
                if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
                {
                    var product = db.Products
                        .Include(p => p.ProductImages)
                        .Include(p => p.ProductVariants)
                        .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

                    if (product != null)
                    {
                        var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
                        if (variant != null)
                        {
                            var priceToUse = variant.VariantPrice ??
                                             (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

                            model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
                            {
                                new CheckoutViewModel.BuyNowItemViewModel
                                {
                                    ProductId = product.Id,
                                    ProductTitle = product.Title,
                                    Size = buyNowItem.Size,
                                    Quantity = buyNowItem.Quantity,
                                    Price = priceToUse,
                                    ProductImages = product.ProductImages.ToList()
                                }
                            };
                            model.TotalAmount = buyNowItem.Quantity * priceToUse;
                        }
                    }
                    TempData["BuyNowItem"] = buyNowItem;
                }
                else
                {
                    model.Cart = GetCart();
                    if (model.Cart != null)
                    {
                        model.TotalAmount = model.Cart.CartDetails.Sum(item =>
                        {
                            var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                            decimal itemPrice = itemVariant?.VariantPrice ??
                                               (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
                            return itemPrice * item.Quantity;
                        });
                    }
                }
                return View(model);
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var orderItems = new List<OrderDetail>();
                    decimal totalAmount = 0;
                    int totalQuantity = 0;

                    if (TempData["BuyNowItem"] is BuyNowItem buyNowItem)
                    {
                        var product = db.Products
                            .Include(p => p.ProductVariants)
                            .FirstOrDefault(p => p.Id == buyNowItem.ProductId && p.IsActive);

                        if (product == null)
                        {
                            throw new Exception("Sản phẩm không tồn tại.");
                        }

                        var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNowItem.Size);
                        if (variant == null || variant.StockQuantity < buyNowItem.Quantity)
                        {
                            ModelState.AddModelError("", $"Sản phẩm {product.Title} (Size: {buyNowItem.Size}) chỉ còn {variant?.StockQuantity ?? 0} trong kho.");
                            model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
                            {
                                new CheckoutViewModel.BuyNowItemViewModel
                                {
                                    ProductId = product.Id,
                                    ProductTitle = product.Title,
                                    Size = buyNowItem.Size,
                                    Quantity = buyNowItem.Quantity,
                                    Price = variant?.VariantPrice ?? (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price,
                                    ProductImages = product.ProductImages.ToList()
                                }
                            };
                            model.TotalAmount = buyNowItem.Quantity * (variant?.VariantPrice ?? (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price);
                            TempData["BuyNowItem"] = buyNowItem;
                            return View(model);
                        }

                        var priceToUse = variant.VariantPrice ??
                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

                        orderItems.Add(new OrderDetail
                        {
                            ProductId = product.Id,
                            Price = priceToUse,
                            Quantity = buyNowItem.Quantity
                        });

                        totalAmount = buyNowItem.Quantity * priceToUse;
                        totalQuantity = buyNowItem.Quantity;

                        variant.StockQuantity -= buyNowItem.Quantity;
                    }
                    else
                    {
                        var cart = GetCart();
                        if (cart == null || !cart.CartDetails.Any())
                        {
                            TempData["Error"] = "Giỏ hàng của bạn trống.";
                            return RedirectToAction("Index", "Home");
                        }

                        foreach (var item in cart.CartDetails)
                        {
                            var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                            if (variant == null || variant.StockQuantity < item.Quantity)
                            {
                                ModelState.AddModelError("", $"Sản phẩm {item.Product.Title} (Size: {item.Size}) chỉ còn {variant?.StockQuantity ?? 0} trong kho.");
                                model.Cart = cart;
                                model.TotalAmount = cart.CartDetails.Sum(i =>
                                {
                                    var v = i.Product.ProductVariants.FirstOrDefault(v => v.Size == i.Size);
                                    decimal p = v?.VariantPrice ??
                                                (i.Product.DiscountPrice < i.Product.Price ? i.Product.DiscountPrice : i.Product.Price) ?? i.Product.Price;
                                    return p * i.Quantity;
                                });
                                return View(model);
                            }

                            var priceToUse = variant.VariantPrice ??
                                             (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;

                            orderItems.Add(new OrderDetail
                            {
                                ProductId = item.ProductId,
                                Price = priceToUse,
                                Quantity = item.Quantity
                            });

                            totalAmount += item.Quantity * priceToUse;
                            totalQuantity += item.Quantity;

                            variant.StockQuantity -= item.Quantity;
                        }
                    }

                    var order = new Order
                    {
                        CustomerId = User.Identity.GetUserId(),
                        CustomerName = model.FullName,
                        Phone = model.PhoneNumber,
                        Address = model.Address,
                        Email = model.Email,
                        TotalAmount = totalAmount,
                        Quantity = totalQuantity,
                        TypePayment = model.PaymentMethod,
                        Status = "Pending",
                        CreatedDate = DateTime.Now,
                        CreatedBy = User.Identity.Name
                    };

                    db.Orders.Add(order);
                    db.SaveChanges();

                    foreach (var item in orderItems)
                    {
                        item.OrderId = order.Id;
                        db.OrderDetails.Add(item);
                    }

                    if (model.PaymentMethod == "VNPAY")
                    {
                        var paymentUrl = CreateVNPayPayment(order, model);
                        if (!string.IsNullOrEmpty(paymentUrl))
                        {
                            transaction.Commit();
                            return Redirect(paymentUrl);
                        }
                        else
                        {
                            transaction.Rollback();
                            ModelState.AddModelError("", "Không thể tạo link thanh toán VNPAY. Vui lòng thử lại sau.");
                            if (TempData["BuyNowItem"] is BuyNowItem buyNow)
                            {
                                var product = db.Products
                                    .Include(p => p.ProductImages)
                                    .Include(p => p.ProductVariants)
                                    .FirstOrDefault(p => p.Id == buyNow.ProductId && p.IsActive);

                                if (product != null)
                                {
                                    var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNow.Size);
                                    if (variant != null)
                                    {
                                        var priceToUse = variant.VariantPrice ??
                                                         (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

                                        model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
                                        {
                                            new CheckoutViewModel.BuyNowItemViewModel
                                            {
                                                ProductId = product.Id,
                                                ProductTitle = product.Title,
                                                Size = buyNow.Size,
                                                Quantity = buyNow.Quantity,
                                                Price = priceToUse,
                                                ProductImages = product.ProductImages.ToList()
                                            }
                                        };
                                        model.TotalAmount = buyNow.Quantity * priceToUse;
                                    }
                                }
                                TempData["BuyNowItem"] = buyNow;
                            }
                            else
                            {
                                model.Cart = GetCart();
                                if (model.Cart != null)
                                {
                                    model.TotalAmount = model.Cart.CartDetails.Sum(item =>
                                    {
                                        var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                                        decimal itemPrice = itemVariant?.VariantPrice ??
                                                           (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
                                        return itemPrice * item.Quantity;
                                    });
                                }
                            }
                            return View(model);
                        }
                    }

                    var payment = new Payment
                    {
                        OrderId = order.Id,
                        Amount = order.TotalAmount,
                        PaymentMethod = order.TypePayment,
                        Status = "Completed",
                        PaymentDate = DateTime.Now
                    };
                    db.Payments.Add(payment);

                    if (!(TempData["BuyNowItem"] is BuyNowItem))
                    {
                        var cart = GetCart();
                        if (cart != null)
                        {
                            db.CartDetails.RemoveRange(cart.CartDetails);
                            db.Carts.Remove(cart);
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    SendOrderConfirmationEmail(order);

                    TempData["SuccessMessage"] = "Đơn hàng của bạn đã được đặt thành công! Một email xác nhận đã được gửi.";
                    return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", $"Đã xảy ra lỗi khi xử lý đơn hàng: {ex.Message}");
                    if (TempData["BuyNowItem"] is BuyNowItem buyNow)
                    {
                        var product = db.Products
                            .Include(p => p.ProductImages)
                            .Include(p => p.ProductVariants)
                            .FirstOrDefault(p => p.Id == buyNow.ProductId && p.IsActive);

                        if (product != null)
                        {
                            var variant = product.ProductVariants.FirstOrDefault(v => v.Size == buyNow.Size);
                            if (variant != null)
                            {
                                var priceToUse = variant.VariantPrice ??
                                                 (product.DiscountPrice < product.Price ? product.DiscountPrice : product.Price) ?? product.Price;

                                model.BuyNowItems = new List<CheckoutViewModel.BuyNowItemViewModel>
                                {
                                    new CheckoutViewModel.BuyNowItemViewModel
                                    {
                                        ProductId = product.Id,
                                        ProductTitle = product.Title,
                                        Size = buyNow.Size,
                                        Quantity = buyNow.Quantity,
                                        Price = priceToUse,
                                        ProductImages = product.ProductImages.ToList()
                                    }
                                };
                                model.TotalAmount = buyNow.Quantity * priceToUse;
                            }
                        }
                        TempData["BuyNowItem"] = buyNow;
                    }
                    else
                    {
                        model.Cart = GetCart();
                        if (model.Cart != null)
                        {
                            model.TotalAmount = model.Cart.CartDetails.Sum(item =>
                            {
                                var itemVariant = item.Product.ProductVariants.FirstOrDefault(v => v.Size == item.Size);
                                decimal itemPrice = itemVariant?.VariantPrice ??
                                                   (item.Product.DiscountPrice < item.Product.Price ? item.Product.DiscountPrice : item.Product.Price) ?? item.Product.Price;
                                return itemPrice * item.Quantity;
                            });
                        }
                    }
                    return View(model);
                }
            }
        }

        private string CreateVNPayPayment(Order order, CheckoutViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(vnp_HashSecret))
                {
                    System.Diagnostics.Debug.WriteLine("Error: vnp_HashSecret is not configured.");
                    return null;
                }

                var vnpay = new VnPayLibrary();
                vnpay.AddRequestData("vnp_Version", "2.1.0");
                vnpay.AddRequestData("vnp_Command", "pay");
                vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
                vnpay.AddRequestData("vnp_Amount", ((long)(order.TotalAmount * 100)).ToString());
                vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                vnpay.AddRequestData("vnp_CurrCode", "VND");
                vnpay.AddRequestData("vnp_IpAddr", Request.UserHostAddress ?? "127.0.0.1");
                vnpay.AddRequestData("vnp_Locale", model.Locale ?? "vn");
                vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {order.Id}");
                vnpay.AddRequestData("vnp_OrderType", "other");
                vnpay.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
                vnpay.AddRequestData("vnp_TxnRef", order.Id.ToString());

                if (!string.IsNullOrEmpty(model.TypePaymentVN))
                {
                    switch (model.TypePaymentVN)
                    {
                        case "1":
                            vnpay.AddRequestData("vnp_BankCode", "VNPAYQR");
                            break;
                        case "2":
                            if (!string.IsNullOrEmpty(model.VnpBankCode))
                            {
                                vnpay.AddRequestData("vnp_BankCode", model.VnpBankCode);
                            }
                            break;
                        case "3":
                            vnpay.AddRequestData("vnp_BankCode", "INTCARD");
                            break;
                    }
                }

                string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
                System.Diagnostics.Debug.WriteLine($"Payment URL: {paymentUrl}");
                return paymentUrl;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"VNPAY Error: {ex.Message}");
                return null;
            }
        }

        public ActionResult VnpayReturn()
        {
            try
            {
                if (Request.QueryString.Count > 0)
                {
                    var vnpay = new VnPayLibrary();
                    foreach (string s in Request.QueryString.AllKeys)
                    {
                        if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                        {
                            vnpay.AddResponseData(s, Request.QueryString[s]);
                            System.Diagnostics.Debug.WriteLine($"Query Param: {s} = {Request.QueryString[s]}");
                        }
                    }

                    if (string.IsNullOrEmpty(vnp_HashSecret))
                    {
                        ViewBag.Error = "vnp_HashSecret không được cấu hình.";
                        return View();
                    }

                    string orderCode = vnpay.GetResponseData("vnp_TxnRef");
                    long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
                    string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                    string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                    string vnp_SecureHash = Request.QueryString["vnp_SecureHash"];
                    long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;

                    string dataForHash = vnpay.GetResponseDataForHash();
                    string calculatedHash = vnpay.HmacSha512(vnp_HashSecret, dataForHash);
                    bool checkSignature = calculatedHash.Equals(vnp_SecureHash, StringComparison.InvariantCultureIgnoreCase);

                    System.Diagnostics.Debug.WriteLine($"Data for Hash: {dataForHash}");
                    System.Diagnostics.Debug.WriteLine($"Received Hash: {vnp_SecureHash}");
                    System.Diagnostics.Debug.WriteLine($"Calculated Hash: {calculatedHash}");
                    System.Diagnostics.Debug.WriteLine($"Signature Valid: {checkSignature}");

                    if (checkSignature)
                    {
                        if (int.TryParse(orderCode, out int orderId))
                        {
                            var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                            if (order != null && order.TotalAmount == vnp_Amount)
                            {
                                if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                                {
                                    order.Status = "Confirmed";
                                    var payment = db.Payments.FirstOrDefault(p => p.OrderId == orderId) ?? new Payment
                                    {
                                        OrderId = orderId,
                                        Amount = order.TotalAmount,
                                        PaymentMethod = "VNPAY",
                                        Status = "Completed",
                                        PaymentDate = DateTime.Now
                                    };
                                    db.Payments.Add(payment);

                                    var cart = GetCart();
                                    if (cart != null)
                                    {
                                        db.CartDetails.RemoveRange(cart.CartDetails);
                                        db.Carts.Remove(cart);
                                    }

                                    db.SaveChanges();

                                    SendOrderConfirmationEmail(order);

                                    ViewBag.SuccessMessage = "Đơn hàng của bạn đã được thanh toán thành công qua VNPAY! Một email xác nhận đã được gửi.";
                                    ViewBag.OrderId = orderId;
                                    ViewBag.Amount = order.TotalAmount;
                                    ViewBag.TransactionNo = vnpayTranId;
                                    return View();
                                }
                                else
                                {
                                    ViewBag.Error = $"Thanh toán qua VNPAY thất bại. Mã lỗi: {vnp_ResponseCode}";
                                    ViewBag.ResponseCode = vnp_ResponseCode;
                                    return View();
                                }
                            }
                            else
                            {
                                ViewBag.Error = "Số tiền không khớp hoặc đơn hàng không tồn tại.";
                                return View();
                            }
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Chữ ký không hợp lệ.";
                        return View();
                    }
                }

                ViewBag.Error = "Yêu cầu không hợp lệ.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi khi xử lý VNPAY Return: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"VNPAY Return Error: {ex.Message}");
                return View();
            }
        }

        [HttpPost]
        public ActionResult VnpayNotify()
        {
            try
            {
                if (Request.QueryString.Count > 0)
                {
                    var vnpay = new VnPayLibrary();
                    foreach (string s in Request.QueryString.AllKeys)
                    {
                        if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                        {
                            vnpay.AddResponseData(s, Request.QueryString[s]);
                        }
                    }

                    if (string.IsNullOrEmpty(vnp_HashSecret))
                    {
                        System.Diagnostics.Debug.WriteLine("Error: vnp_HashSecret is not configured.");
                        return Json(new { RspCode = "99", Message = "Invalid request" });
                    }

                    string orderCode = vnpay.GetResponseData("vnp_TxnRef");
                    long vnpayTranId = Convert.ToInt64(vnpay.GetResponseData("vnp_TransactionNo"));
                    string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                    string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                    string vnp_SecureHash = Request.QueryString["vnp_SecureHash"];
                    long vnp_Amount = Convert.ToInt64(vnpay.GetResponseData("vnp_Amount")) / 100;

                    string dataForHash = vnpay.GetResponseDataForHash();
                    string calculatedHash = vnpay.HmacSha512(vnp_HashSecret, dataForHash);
                    bool checkSignature = calculatedHash.Equals(vnp_SecureHash, StringComparison.InvariantCultureIgnoreCase);

                    System.Diagnostics.Debug.WriteLine($"Data for Hash: {dataForHash}");
                    System.Diagnostics.Debug.WriteLine($"Received Hash: {vnp_SecureHash}");
                    System.Diagnostics.Debug.WriteLine($"Calculated Hash: {calculatedHash}");
                    System.Diagnostics.Debug.WriteLine($"Signature Valid: {checkSignature}");

                    if (checkSignature)
                    {
                        if (int.TryParse(orderCode, out int orderId))
                        {
                            var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                            if (order != null && order.TotalAmount == vnp_Amount)
                            {
                                if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                                {
                                    order.Status = "Confirmed";
                                    var payment = db.Payments.FirstOrDefault(p => p.OrderId == orderId) ?? new Payment
                                    {
                                        OrderId = orderId,
                                        Amount = order.TotalAmount,
                                        PaymentMethod = "VNPAY",
                                        Status = "Completed",
                                        PaymentDate = DateTime.Now
                                    };
                                    db.Payments.Add(payment);

                                    db.SaveChanges();

                                    return Json(new { RspCode = "00", Message = "Confirm Success" });
                                }
                                else
                                {
                                    return Json(new { RspCode = vnp_ResponseCode, Message = "Transaction Failed" });
                                }
                            }
                            else
                            {
                                return Json(new { RspCode = "01", Message = "Order not found or amount mismatch" });
                            }
                        }
                        else
                        {
                            return Json(new { RspCode = "02", Message = "Invalid order code" });
                        }
                    }
                    else
                    {
                        return Json(new { RspCode = "97", Message = "Invalid signature" });
                    }
                }

                return Json(new { RspCode = "99", Message = "Invalid request" });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"VNPAY Notify Error: {ex.Message}");
                return Json(new { RspCode = "99", Message = "Invalid request" });
            }
        }

        public ActionResult OrderConfirmation(int orderId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.Identity.GetUserId();

            var order = db.Orders
                .Include(o => o.OrderDetails.Select(od => od.Product.ProductImages))
                .Include(o => o.OrderDetails.Select(od => od.Product.ProductVariants))
                .FirstOrDefault(o => o.Id == orderId && o.CustomerId == userId);

            if (order == null)
            {
                return HttpNotFound();
            }

            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            if (TempData["EmailError"] != null)
            {
                ViewBag.EmailError = TempData["EmailError"];
            }

            return View(order);
        }

        [Authorize]
        public ActionResult OrderHistory()
        {
            var userId = User.Identity.GetUserId();
            var orders = db.Orders
                .Where(o => o.CustomerId == userId)
                .OrderByDescending(o => o.CreatedDate)
                .ToList();

            return View(orders);
        }

        private void SendOrderConfirmationEmail(Order order)
        {
            try
            {
                if (string.IsNullOrEmpty(order.Email))
                {
                    TempData["EmailError"] = "Email khách hàng không hợp lệ. Không thể gửi email xác nhận.";
                    System.Diagnostics.Debug.WriteLine("Error sending email: Customer email is empty or null.");
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"Sending email to: {order.Email}");

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("proby949@gmail.com", "cwsq oyoa aamj dvsp"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("proby949@gmail.com", "Hệ thống bán hàng"),
                    Subject = $"Xác nhận đơn hàng #{order.Id}",
                    Body = $@"<h2>Xác nhận đơn hàng</h2>
                            <p>Cảm ơn bạn đã đặt hàng! Dưới đây là thông tin đơn hàng của bạn:</p>
                            <p><strong>Mã đơn hàng:</strong> {order.Id}</p>
                            <p><strong>Ngày đặt hàng:</strong> {order.CreatedDate?.ToString("dd/MM/yyyy HH:mm")}</p>
                            <p><strong>Họ và tên:</strong> {order.CustomerName}</p>
                            <p><strong>Địa chỉ giao hàng:</strong> {order.Address}</p>
                            <p><strong>Số điện thoại:</strong> {order.Phone}</p>
                            <p><strong>Phương thức thanh toán:</strong> {order.TypePayment}</p>
                            <h3>Chi tiết đơn hàng:</h3>
                            <ul>
                            {string.Join("", order.OrderDetails.Select(item =>
                                $"<li>{item.Product.Title} (Số lượng: {item.Quantity}) - {item.Price.ToString("N0")}đ</li>"))}
                            </ul>
                            <p><strong>Tổng cộng:</strong> {order.TotalAmount.ToString("N0")}đ</p>",
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(order.Email);
                mailMessage.CC.Add("proby949@gmail.com");

                smtpClient.Send(mailMessage);

                System.Diagnostics.Debug.WriteLine($"Email sent successfully to: {order.Email}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending email to {order.Email}: {ex.Message}");
                TempData["EmailError"] = $"Không thể gửi email xác nhận đến {order.Email}. Lỗi: {ex.Message}. Vui lòng liên hệ hỗ trợ.";
            }
        }
    }

    public class VnPayLibrary
    {
        private SortedList<string, string> _requestData = new SortedList<string, string>(new VnPayCompare());
        private SortedList<string, string> _responseData = new SortedList<string, string>(new VnPayCompare());

        public void AddRequestData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _requestData[key] = value;
            }
        }

        public void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData[key] = value;
            }
        }

        public string GetResponseData(string key)
        {
            return _responseData.TryGetValue(key, out string value) ? value : "";
        }

        public string GetResponseDataForHash()
        {
            var data = new SortedList<string, string>(_responseData);
            data.Remove("vnp_SecureHash");
            data.Remove("vnp_SecureHashType");
            return string.Join("&", data.Select(kv => $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));
        }

        public string CreateRequestUrl(string baseUrl, string vnp_HashSecret)
        {
            var data = new StringBuilder();
            foreach (var pair in _requestData)
            {
                if (!string.IsNullOrEmpty(pair.Value))
                {
                    data.Append(WebUtility.UrlEncode(pair.Key) + "=" + WebUtility.UrlEncode(pair.Value) + "&");
                }
            }

            var queryString = data.ToString().TrimEnd('&');
            var secureHash = HmacSha512(vnp_HashSecret, queryString);

            return baseUrl + "?" + queryString + "&vnp_SecureHash=" + secureHash;
        }

        public string HmacSha512(string key, string data)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hash = hmac.ComputeHash(dataBytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }
}