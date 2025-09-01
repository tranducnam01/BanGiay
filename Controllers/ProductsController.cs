using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using ProjectBanHang.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProjectBanHang.Controllers
{
    public class ProductsController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public ProductsController()
        {
            _httpClient.BaseAddress = new Uri("http://localhost:53846/"); // Cập nhật port thực tế của API
        }

        public async Task<ActionResult> Index(
            string searchString = null,
            int? categoryId = null,
            string sortOrder = null,
            int page = 1,
            int pageSize = 20,
            bool? isHome = null,
            bool? isSale = null,
            bool? isHot = null,
            string priceRange = null,
            string size = null,
            int? brandId = null)
        {
            try
            {
                // Log để kiểm tra tham số
                System.Diagnostics.Debug.WriteLine($"Received Parameters: searchString={searchString}, categoryId={categoryId}, sortOrder={sortOrder}, page={page}, pageSize={pageSize}, isHome={isHome}, isSale={isSale}, isHot={isHot}, priceRange={priceRange}, size={size}, brandId={brandId}");

                // Xây dựng query string cho API
                var query = $"?page={page}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(searchString))
                    query += $"&searchString={searchString}";
                if (categoryId.HasValue && categoryId.Value > 0)
                    query += $"&categoryId={categoryId}";
                if (!string.IsNullOrEmpty(sortOrder))
                    query += $"&sortOrder={sortOrder}";
                if (isHome.HasValue)
                    query += $"&isHome={isHome.Value}";
                if (isSale.HasValue)
                    query += $"&isSale={isSale.Value}";
                if (isHot.HasValue)
                    query += $"&isHot={isHot.Value}";
                if (!string.IsNullOrEmpty(priceRange))
                    query += $"&priceRange={priceRange}";
                if (!string.IsNullOrEmpty(size))
                    query += $"&size={size}";
                if (brandId.HasValue && brandId.Value > 0)
                    query += $"&brandId={brandId}";

                System.Diagnostics.Debug.WriteLine($"API Query: api/APIpro{query}");

                // Gọi API để lấy danh sách sản phẩm
                var response = await _httpClient.GetAsync($"api/APIpro{query}");
                List<ProductDisplayModel> products = new List<ProductDisplayModel>();
                Pagination pagination = new Pagination();
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Products): {jsonString}");
                    var apiResponse = JsonConvert.DeserializeObject<ProductApiResponse>(jsonString);
                    products = apiResponse?.Products ?? new List<ProductDisplayModel>();
                    pagination = apiResponse?.Pagination ?? new Pagination();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"API call failed: {response.StatusCode}");
                    return View("Error");
                }

                // Lấy danh sách danh mục, thương hiệu, và kích thước để hiển thị bộ lọc
                using (var db = new ProDBContext())
                {
                    ViewBag.Categories = db.ProductCategories.Where(c => c.IsActive).ToList();
                    ViewBag.Brands = db.Brands.Where(b => b.IsActive).ToList();
                    ViewBag.Sizes = db.ProductVariants.Select(v => v.Size).Distinct().ToList();
                }

                // Truyền dữ liệu vào View
                ViewBag.Products = products;
                ViewBag.Pagination = pagination;
                ViewBag.SearchString = searchString;
                ViewBag.CategoryId = categoryId;
                ViewBag.SortOrder = sortOrder;
                ViewBag.IsHome = isHome;
                ViewBag.IsSale = isSale;
                ViewBag.IsHot = isHot;
                ViewBag.PriceRange = priceRange;
                ViewBag.Size = size;
                ViewBag.BrandId = brandId;

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Products Index: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return View("Error");
            }
        }

        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/APIpro/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<ProductDisplayModel>(jsonString);
                    ViewBag.Product = product;
                    return View();
                }
                System.Diagnostics.Debug.WriteLine($"API call failed for Details: {response.StatusCode}");
                return View("Error");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Details: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return View("Error");
            }
        }
    }
}