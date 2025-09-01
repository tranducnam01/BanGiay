using ProjectBanHang.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private ProDBContext db = new ProDBContext();

        // GET: Admin/Products (Danh sách sản phẩm)
        public ActionResult Index(string searchString, int? categoryId, string sortOrder, int page = 1)
        {
            const int pageSize = 5; // Số sản phẩm mỗi trang

            // Lưu các giá trị bộ lọc và sắp xếp vào ViewBag để giữ trạng thái trên giao diện
            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortOrder = sortOrder;

            // Lấy danh sách danh mục để hiển thị trong bộ lọc
            ViewBag.Categories = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", categoryId);

            // Truy vấn sản phẩm
            var productsQuery = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductCategory)
                .Include(p => p.Brand)
                .AsQueryable();

            // Nếu có từ khóa tìm kiếm, lọc sản phẩm theo Title hoặc ProductCode
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Title.ToLower().Contains(searchString) ||
                    p.ProductCode.ToLower().Contains(searchString));
            }

            // Nếu có danh mục được chọn, lọc theo ProductCategoryId
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                productsQuery = productsQuery.Where(p => p.ProductCategoryId == categoryId.Value);
            }

            // Sắp xếp sản phẩm
            switch (sortOrder)
            {
                case "price_asc":
                    productsQuery = productsQuery.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    productsQuery = productsQuery.OrderByDescending(p => p.Price);
                    break;
                default:
                    productsQuery = productsQuery.OrderByDescending(p => p.CreatedDate); // Mặc định sắp xếp theo ngày tạo (mới nhất trước)
                    break;
            }

            // Tính tổng số sản phẩm
            var totalItems = productsQuery.Count();

            // Lấy sản phẩm cho trang hiện tại
            var products = productsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Ánh xạ sang ProductViewModel
            var model = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Title = p.Title,
                ProductCode = p.ProductCode,
                Description = p.Description,
                Detail = p.Detail,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                DiscountPercentage = p.DiscountPercentage,
                IsHome = p.IsHome,
                IsSale = p.IsSale,
                IsFeature = p.IsFeature,
                IsHot = p.IsHot,
                ProductCategoryId = p.ProductCategoryId,
                ProductCategoryTitle = p.ProductCategory?.Title,
                BrandId = p.BrandId,
                BrandTitle = p.Brand?.Title,
                SeoTitle = p.SeoTitle,
                SeoDescription = p.SeoDescription,
                SeoKeywords = p.SeoKeywords,
                Alias = p.Alias,
                IsActive = p.IsActive,
                CreatedBy = p.CreatedBy,
                CreatedDate = p.CreatedDate,
                ModifiedBy = p.ModifiedBy,
                ModifiedDate = p.ModifiedDate,
                ProductImages = p.ProductImages.ToList(),
                ProductVariants = p.ProductVariants.ToList()
            }).ToList();

            // Tạo đối tượng phân trang
            ViewBag.Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalItems = totalItems,
                PageSize = pageSize,
                SearchString = searchString
            };

            return View(model);
        }

        // GET: Admin/Products/Details/5 (Xem chi tiết sản phẩm)
        public ActionResult Details(int id)
        {
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductCategory)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            var model = new ProductViewModel
            {
                Id = product.Id,
                Title = product.Title,
                ProductCode = product.ProductCode,
                Description = product.Description,
                Detail = product.Detail,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                DiscountPercentage = product.DiscountPercentage,
                IsHome = product.IsHome,
                IsSale = product.IsSale,
                IsFeature = product.IsFeature,
                IsHot = product.IsHot,
                ProductCategoryId = product.ProductCategoryId,
                ProductCategoryTitle = product.ProductCategory?.Title ?? "Không có danh mục",
                BrandId = product.BrandId,
                BrandTitle = product.Brand?.Title ?? "Không có thương hiệu",
                SeoTitle = product.SeoTitle,
                SeoDescription = product.SeoDescription,
                SeoKeywords = product.SeoKeywords,
                Alias = product.Alias,
                IsActive = product.IsActive,
                CreatedBy = product.CreatedBy,
                CreatedDate = product.CreatedDate,
                ModifiedBy = product.ModifiedBy,
                ModifiedDate = product.ModifiedDate,
                ProductImages = product.ProductImages.ToList(),
                ProductVariants = product.ProductVariants.ToList()
            };

            return View(model);
        }

        // GET: Admin/Products/Create (Tạo mới sản phẩm)
        public ActionResult Create()
        {
            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories, "Id", "Title");
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Title");
            return View(new ProductViewModel());
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductViewModel model, List<HttpPostedFileBase> ImageFiles)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra giá gốc
                if (model.Price <= 0)
                {
                    ModelState.AddModelError("Price", "Giá gốc phải lớn hơn 0.");
                    ViewBag.ProductCategoryId = new SelectList(db.ProductCategories, "Id", "Title", model.ProductCategoryId);
                    ViewBag.BrandId = new SelectList(db.Brands, "Id", "Title", model.BrandId);
                    return View(model);
                }

                // Tạo sản phẩm
                var product = new Product
                {
                    Title = model.Title,
                    ProductCode = model.ProductCode,
                    Description = model.Description,
                    Detail = model.Detail,
                    Price = model.Price,
                    IsHome = model.IsHome,
                    IsSale = model.IsSale,
                    IsFeature = model.IsFeature,
                    IsHot = model.IsHot,
                    ProductCategoryId = model.ProductCategoryId,
                    BrandId = model.BrandId,
                    SeoTitle = model.SeoTitle,
                    SeoDescription = model.SeoDescription,
                    SeoKeywords = model.SeoKeywords,
                    Alias = model.Alias,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity.Name
                };

                // Xử lý giá giảm và phần trăm giảm giá
                if (model.DiscountPrice.HasValue && model.DiscountPrice.Value > 0 && model.DiscountPrice.Value < model.Price)
                {
                    product.DiscountPrice = model.DiscountPrice;
                    product.DiscountPercentage = ((model.Price - model.DiscountPrice.Value) / model.Price) * 100;
                }
                else if (model.DiscountPercentage.HasValue && model.DiscountPercentage.Value > 0 && model.DiscountPercentage.Value <= 100)
                {
                    product.DiscountPercentage = model.DiscountPercentage;
                    product.DiscountPrice = model.Price * (1 - model.DiscountPercentage.Value / 100);
                }
                else
                {
                    product.DiscountPrice = null;
                    product.DiscountPercentage = null;
                }

                // Thêm sản phẩm vào cơ sở dữ liệu
                db.Products.Add(product);
                db.SaveChanges();

                // Xử lý hình ảnh
                if (ImageFiles != null && ImageFiles.Any(f => f != null))
                {
                    foreach (var file in ImageFiles.Where(f => f != null))
                    {
                        if (file.ContentLength > 5 * 1024 * 1024) // Giới hạn 5MB
                        {
                            ModelState.AddModelError("ImageFiles", "Hình ảnh không được lớn hơn 5MB.");
                            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", model.ProductCategoryId);
                            ViewBag.BrandId = new SelectList(db.Brands.Where(b => b.IsActive), "Id", "Title", model.BrandId);
                            return View(model);
                        }

                        using (var memoryStream = new MemoryStream())
                        {
                            file.InputStream.CopyTo(memoryStream);
                            var imageData = memoryStream.ToArray();

                            db.ProductImages.Add(new ProductImage
                            {
                                ProductId = product.Id,
                                ImageData = imageData,
                                IsDefault = !db.ProductImages.Any(i => i.ProductId == product.Id && i.IsDefault)
                            });
                        }
                    }
                    db.SaveChanges();
                }

                // Xử lý biến thể
                if (model.ProductVariants != null && model.ProductVariants.Any())
                {
                    foreach (var variant in model.ProductVariants)
                    {
                        variant.ProductId = product.Id;
                        db.ProductVariants.Add(variant);
                    }
                    db.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories, "Id", "Title", model.ProductCategoryId);
            ViewBag.BrandId = new SelectList(db.Brands, "Id", "Title", model.BrandId);
            return View(model);
        }

        // GET: Admin/Products/Edit/5 (Sửa sản phẩm)
        public ActionResult Edit(int id)
        {
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductCategory)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            var model = new ProductViewModel
            {
                Id = product.Id,
                Title = product.Title,
                ProductCode = product.ProductCode,
                Description = product.Description,
                Detail = product.Detail,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                DiscountPercentage = product.DiscountPercentage,
                IsHome = product.IsHome,
                IsSale = product.IsSale,
                IsFeature = product.IsFeature,
                IsHot = product.IsHot,
                ProductCategoryId = product.ProductCategoryId,
                ProductCategoryTitle = product.ProductCategory?.Title ?? "Không có danh mục",
                BrandId = product.BrandId,
                BrandTitle = product.Brand?.Title ?? "Không có thương hiệu",
                SeoTitle = product.SeoTitle,
                SeoDescription = product.SeoDescription,
                SeoKeywords = product.SeoKeywords,
                Alias = product.Alias,
                IsActive = product.IsActive,
                CreatedBy = product.CreatedBy,
                CreatedDate = product.CreatedDate,
                ModifiedBy = product.ModifiedBy,
                ModifiedDate = product.ModifiedDate,
                ProductImages = product.ProductImages.ToList(),
                ProductVariants = product.ProductVariants.ToList()
            };

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", model.ProductCategoryId);
            ViewBag.BrandId = new SelectList(db.Brands.Where(b => b.IsActive), "Id", "Title", model.BrandId);
            return View(model);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductViewModel model, List<HttpPostedFileBase> ImageFiles)
        {
            if (ModelState.IsValid)
            {
                var product = db.Products
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .FirstOrDefault(p => p.Id == model.Id);

                if (product == null)
                {
                    return HttpNotFound();
                }

                // Kiểm tra giá gốc
                if (model.Price <= 0)
                {
                    ModelState.AddModelError("Price", "Giá gốc phải lớn hơn 0.");
                    ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", model.ProductCategoryId);
                    ViewBag.BrandId = new SelectList(db.Brands.Where(b => b.IsActive), "Id", "Title", model.BrandId);
                    return View(model);
                }

                // Cập nhật thông tin sản phẩm
                product.Title = model.Title;
                product.ProductCode = model.ProductCode;
                product.Description = model.Description;
                product.Detail = model.Detail;
                product.Price = model.Price;

                // Xử lý giá giảm và phần trăm giảm giá
                if (model.DiscountPercentage.HasValue && model.DiscountPercentage.Value > 0 && model.DiscountPercentage.Value <= 100)
                {
                    product.DiscountPercentage = model.DiscountPercentage;
                    product.DiscountPrice = model.Price * (1 - (decimal)model.DiscountPercentage.Value / 100);
                }
                else if (model.DiscountPrice.HasValue && model.DiscountPrice.Value > 0 && model.DiscountPrice.Value < model.Price)
                {
                    product.DiscountPrice = model.DiscountPrice;
                    product.DiscountPercentage = ((model.Price - model.DiscountPrice.Value) / model.Price) * 100;
                }
                else
                {
                    product.DiscountPrice = null;
                    product.DiscountPercentage = null;
                }

                product.IsHome = model.IsHome;
                product.IsSale = model.IsSale;
                product.IsFeature = model.IsFeature;
                product.IsHot = model.IsHot;
                product.ProductCategoryId = model.ProductCategoryId;
                product.BrandId = model.BrandId;
                product.SeoTitle = model.SeoTitle;
                product.SeoDescription = model.SeoDescription;
                product.SeoKeywords = model.SeoKeywords;
                product.Alias = model.Alias;
                product.IsActive = model.IsActive;
                product.ModifiedDate = DateTime.Now;
                product.ModifiedBy = User.Identity.Name;

                // Xử lý hình ảnh
                if (ImageFiles != null && ImageFiles.Any(f => f != null))
                {
                    foreach (var file in ImageFiles.Where(f => f != null))
                    {
                        if (file.ContentLength > 5 * 1024 * 1024) // Giới hạn 5MB
                        {
                            ModelState.AddModelError("ImageFiles", "Hình ảnh không được lớn hơn 5MB.");
                            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", model.ProductCategoryId);
                            ViewBag.BrandId = new SelectList(db.Brands.Where(b => b.IsActive), "Id", "Title", model.BrandId);
                            return View(model);
                        }

                        using (var memoryStream = new MemoryStream())
                        {
                            file.InputStream.CopyTo(memoryStream);
                            var imageData = memoryStream.ToArray();

                            db.ProductImages.Add(new ProductImage
                            {
                                ProductId = product.Id,
                                ImageData = imageData,
                                IsDefault = !product.ProductImages.Any(i => i.IsDefault)
                            });
                        }
                    }
                }

                // Xử lý biến thể (xóa cũ, thêm mới)
                var existingVariants = product.ProductVariants.ToList();
                foreach (var variant in existingVariants)
                {
                    db.ProductVariants.Remove(variant);
                }
                if (model.ProductVariants != null)
                {
                    foreach (var variant in model.ProductVariants)
                    {
                        variant.ProductId = product.Id;
                        db.ProductVariants.Add(variant);
                    }
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ProductCategoryId = new SelectList(db.ProductCategories.Where(c => c.IsActive), "Id", "Title", model.ProductCategoryId);
            ViewBag.BrandId = new SelectList(db.Brands.Where(b => b.IsActive), "Id", "Title", model.BrandId);
            return View(model);
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int id)
        {
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductCategory)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            var model = new ProductViewModel
            {
                Id = product.Id,
                Title = product.Title,
                ProductCode = product.ProductCode,
                Description = product.Description,
                Detail = product.Detail,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                DiscountPercentage = product.DiscountPercentage,
                IsHome = product.IsHome,
                IsSale = product.IsSale,
                IsFeature = product.IsFeature,
                IsHot = product.IsHot,
                ProductCategoryId = product.ProductCategoryId,
                BrandId = product.BrandId,
                SeoTitle = product.SeoTitle,
                SeoDescription = product.SeoDescription,
                SeoKeywords = product.SeoKeywords,
                Alias = product.Alias,
                IsActive = product.IsActive,
                CreatedBy = product.CreatedBy,
                CreatedDate = product.CreatedDate,
                ModifiedBy = product.ModifiedBy,
                ModifiedDate = product.ModifiedDate,
                ProductImages = product.ProductImages.ToList(),
                ProductVariants = product.ProductVariants.ToList()
            };

            ViewBag.ProductCategoryTitle = product.ProductCategory?.Title ?? "Không có danh mục";
            ViewBag.BrandTitle = product.Brand?.Title ?? "Không có thương hiệu";

            return View(model);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Xóa hình ảnh liên quan
            foreach (var image in product.ProductImages.ToList())
            {
                db.ProductImages.Remove(image);
            }

            // Xóa biến thể liên quan
            foreach (var variant in product.ProductVariants.ToList())
            {
                db.ProductVariants.Remove(variant);
            }

            // Xóa sản phẩm
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // POST: Xóa hình ảnh (AJAX)
        [HttpPost]
        public ActionResult DeleteImage(int id)
        {
            var image = db.ProductImages.Find(id);
            if (image != null)
            {
                db.ProductImages.Remove(image);
                db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // POST: Đặt ảnh mặc định (AJAX)
        [HttpPost]
        public ActionResult SetDefaultImage(int id)
        {
            var image = db.ProductImages.Find(id);
            if (image != null)
            {
                var productImages = db.ProductImages.Where(i => i.ProductId == image.ProductId).ToList();
                foreach (var img in productImages)
                {
                    img.IsDefault = img.Id == id;
                }
                db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // POST: Xóa biến thể (AJAX)
        [HttpPost]
        public ActionResult DeleteVariant(int id)
        {
            var variant = db.ProductVariants.Find(id);
            if (variant != null)
            {
                db.ProductVariants.Remove(variant);
                db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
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

    public class PaginationViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        public string SearchString { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}