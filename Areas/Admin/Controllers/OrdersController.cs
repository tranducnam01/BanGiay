using ProjectBanHang.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using System.Data.Entity;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ProDBContext db = new ProDBContext();

        public ActionResult Index()
        {
            var orders = db.Orders
                .OrderByDescending(o => o.CreatedDate)
                .ToList();
            return View(orders);
        }

        public ActionResult Details(int id)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails.Select(od => od.Product.ProductImages))
                .Include(o => o.OrderDetails.Select(od => od.Product.ProductVariants))
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        [HttpPost]
        public JsonResult UpdateStatus(int orderId, string status)
        {
            try
            {
                var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order == null)
                {
                    return Json(new { success = false, message = "Đơn hàng không tồn tại." });
                }

                order.Status = status;
                order.ModifiedDate = DateTime.Now;
                order.ModifiedBy = User.Identity.Name;
                db.SaveChanges();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi: " + ex.Message });
            }
        }
    }
}