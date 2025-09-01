using ProjectBanHang.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BrandsController : Controller
    {
        private ProDBContext db = new ProDBContext();

        // GET: Admin/Brands (Danh sách thương hiệu)
        public ActionResult Index()
        {
            var brands = db.Brands.OrderBy(b => b.Title).ToList();
            return View(brands);
        }

        // GET: Admin/Brands/Details/5 (Xem chi tiết thương hiệu)
        public ActionResult Details(int id)
        {
            var brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // GET: Admin/Brands/Create (Tạo mới thương hiệu)
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Brands/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Brand brand, System.Web.HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra và xử lý upload ảnh
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Kiểm tra kích thước file (giới hạn 5MB)
                    if (imageFile.ContentLength > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("imageFile", "Ảnh không được lớn hơn 5MB.");
                        return View(brand);
                    }

                    // Kiểm tra định dạng file (chỉ cho phép ảnh)
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("imageFile", "Chỉ chấp nhận file ảnh định dạng JPG, JPEG, PNG, hoặc GIF.");
                        return View(brand);
                    }

                    // Chuyển file thành byte[] và lưu vào trường Image
                    using (var memoryStream = new MemoryStream())
                    {
                        imageFile.InputStream.CopyTo(memoryStream);
                        brand.Image = memoryStream.ToArray();
                    }
                }

                // Thiết lập các trường khác
                brand.IsActive = true;
                brand.CreatedDate = DateTime.Now;
                brand.ModifiedDate = DateTime.Now;
                brand.CreatedBy = User.Identity.Name;
                brand.ModifiedBy = User.Identity.Name;

                // Lưu vào cơ sở dữ liệu
                db.Brands.Add(brand);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(brand);
        }


        // GET: Admin/Brands/Edit/5 (Sửa thương hiệu)
        public ActionResult Edit(int id)
        {
            var brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // POST: Admin/Brands/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Brand brand, System.Web.HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                var existingBrand = db.Brands.Find(brand.Id);
                if (existingBrand == null)
                {
                    return HttpNotFound();
                }

                // Cập nhật các trường
                existingBrand.Title = brand.Title;
                existingBrand.Description = brand.Description;
                existingBrand.Link = brand.Link;
                existingBrand.Country = brand.Country;
                existingBrand.SeoTitle = brand.SeoTitle;
                existingBrand.SeoDescription = brand.SeoDescription;
                existingBrand.SeoKeywords = brand.SeoKeywords;
                existingBrand.Alias = brand.Alias;
                existingBrand.IsActive = brand.IsActive;
                existingBrand.ModifiedBy = User.Identity.Name;
                existingBrand.ModifiedDate = DateTime.Now;

                // Xử lý upload ảnh mới (nếu có)
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    // Kiểm tra kích thước file (giới hạn 5MB)
                    if (imageFile.ContentLength > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("imageFile", "Ảnh không được lớn hơn 5MB.");
                        return View(brand);
                    }

                    // Kiểm tra định dạng file (chỉ cho phép ảnh)
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("imageFile", "Chỉ chấp nhận file ảnh định dạng JPG, JPEG, PNG, hoặc GIF.");
                        return View(brand);
                    }

                    // Chuyển file thành byte[] và lưu vào trường Image
                    using (var memoryStream = new MemoryStream())
                    {
                        imageFile.InputStream.CopyTo(memoryStream);
                        existingBrand.Image = memoryStream.ToArray();
                    }
                }

                // Lưu thay đổi vào cơ sở dữ liệu
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(brand);
        }

        // GET: Admin/Brands/Delete/5 (Xóa thương hiệu)
        public ActionResult Delete(int id)
        {
            var brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // POST: Admin/Brands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var brand = db.Brands.Find(id);
            if (brand == null)
            {
                return HttpNotFound();
            }
            db.Brands.Remove(brand);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}