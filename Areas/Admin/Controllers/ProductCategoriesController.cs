using PagedList;
using ProjectBanHang.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ProjectBanHang.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductCategoriesController : Controller
    {
        private readonly ProDBContext _context;

        public ProductCategoriesController()
        {
            _context = new ProDBContext();
        }

        // GET: Admin/ProductCategories
        public ActionResult Index(string sortOrder, string searchString, int? page)
        {
            ViewBag.TitleSortParm = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewBag.DateSortParm = sortOrder == "Date" ? "date_desc" : "Date";

            var categories = _context.ProductCategories.AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(c => c.Title.Contains(searchString) || c.Description.Contains(searchString));
            }

            // Sắp xếp
            switch (sortOrder)
            {
                case "title_desc":
                    categories = categories.OrderByDescending(c => c.Title);
                    break;
                case "Date":
                    categories = categories.OrderBy(c => c.CreatedDate);
                    break;
                case "date_desc":
                    categories = categories.OrderByDescending(c => c.CreatedDate);
                    break;
                default:
                    categories = categories.OrderBy(c => c.Title);
                    break;
            }

            // Phân trang
            int pageSize = 10;
            int pageNumber = (page ?? 1);
            var pagedCategories = categories.ToPagedList(pageNumber, pageSize);

            ViewBag.SearchString = searchString;
            return View(pagedCategories);
        }

        // GET: Admin/ProductCategories/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var category = _context.ProductCategories
                .Include(c => c.Products)
                .Include(c => c.ParentCategory)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // GET: Admin/ProductCategories/Create
        public ActionResult Create()
        {
            ViewBag.ParentCategories = new SelectList(_context.ProductCategories.Where(c => c.IsActive).ToList(), "Id", "Title");
            return View();
        }

        // POST: Admin/ProductCategories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductCategory category)
        {
            if (ModelState.IsValid)
            {
                category.CreatedDate = DateTime.Now;
                category.CreatedBy = User.Identity.Name; // Lấy tên người dùng hiện tại
                _context.ProductCategories.Add(category);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ParentCategories = new SelectList(_context.ProductCategories.Where(c => c.IsActive).ToList(), "Id", "Title", category.ParentId);
            return View(category);
        }

        // GET: Admin/ProductCategories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var category = _context.ProductCategories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            ViewBag.ParentCategories = new SelectList(_context.ProductCategories.Where(c => c.IsActive && c.Id != id).ToList(), "Id", "Title", category.ParentId);
            return View(category);
        }

        // POST: Admin/ProductCategories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductCategory category)
        {
            if (ModelState.IsValid)
            {
                var existingCategory = _context.ProductCategories.Find(category.Id);
                if (existingCategory == null)
                {
                    return HttpNotFound();
                }

                existingCategory.Title = category.Title;
                existingCategory.Description = category.Description;
                existingCategory.Icon = category.Icon;
                existingCategory.ParentId = category.ParentId;
                existingCategory.DisplayOrder = category.DisplayOrder;
                existingCategory.SeoTitle = category.SeoTitle;
                existingCategory.SeoDescription = category.SeoDescription;
                existingCategory.SeoKeywords = category.SeoKeywords;
                existingCategory.Alias = category.Alias;
                existingCategory.IsActive = category.IsActive;
                existingCategory.ModifiedDate = DateTime.Now;
                existingCategory.ModifiedBy = User.Identity.Name;

                _context.Entry(existingCategory).State = EntityState.Modified;
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ParentCategories = new SelectList(_context.ProductCategories.Where(c => c.IsActive && c.Id != category.Id).ToList(), "Id", "Title", category.ParentId);
            return View(category);
        }

        // GET: Admin/ProductCategories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var category = _context.ProductCategories
                .Include(c => c.Products)
                .Include(c => c.ParentCategory)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // POST: Admin/ProductCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var category = _context.ProductCategories
                .Include(c => c.Products)
                .Include(c => c.ParentCategory)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            if (category.Products.Any())
            {
                ModelState.AddModelError("", "Không thể xóa danh mục này vì vẫn còn sản phẩm liên quan.");
                return View(category);
            }

            _context.ProductCategories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}