using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Linq;
using ProjectBanHang.Models;
using System.Collections.Generic;

namespace ProjectBanHang.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public HomeController()
        {
            _httpClient.BaseAddress = new Uri("http://localhost:53846/"); // Thay bằng port thực tế của API
        }

        public async Task<ActionResult> Index(string searchString = null, int? categoryId = null, string sortOrder = null, int page = 1)
        {
            try
            {
                // 1. Lấy sản phẩm cho danh mục "Kèo Ngon Tháng 4" (IsHome = true)
                var featuredQuery = $"?isHome=true&page={page}&pageSize=-1";
                if (!string.IsNullOrEmpty(searchString))
                    featuredQuery += $"&searchString={searchString}";
                if (categoryId.HasValue && categoryId.Value > 0)
                    featuredQuery += $"&categoryId={categoryId}";
                if (!string.IsNullOrEmpty(sortOrder))
                    featuredQuery += $"&sortOrder={sortOrder}";

                var featuredResponse = await _httpClient.GetAsync($"api/APIpro{featuredQuery}");
                List<ProductDisplayModel> featuredProducts = new List<ProductDisplayModel>();
                if (featuredResponse.IsSuccessStatusCode)
                {
                    var jsonString = await featuredResponse.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Featured Products): {jsonString}");
                    var apiResponse = JsonConvert.DeserializeObject<ProductApiResponse>(jsonString);
                    featuredProducts = apiResponse?.Products ?? new List<ProductDisplayModel>();
                }

                // 2. Lấy sản phẩm cho danh mục "Đang Khuyến Mãi" (IsHome = true, IsSale = true)
                var saleQuery = $"?isHome=true&isSale=true&page={page}&pageSize=-1";
                if (!string.IsNullOrEmpty(searchString))
                    saleQuery += $"&searchString={searchString}";
                if (categoryId.HasValue && categoryId.Value > 0)
                    saleQuery += $"&categoryId={categoryId}";
                if (!string.IsNullOrEmpty(sortOrder))
                    saleQuery += $"&sortOrder={sortOrder}";

                var saleResponse = await _httpClient.GetAsync($"api/APIpro{saleQuery}");
                List<ProductDisplayModel> saleProducts = new List<ProductDisplayModel>();
                if (saleResponse.IsSuccessStatusCode)
                {
                    var jsonString = await saleResponse.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Sale Products): {jsonString}");
                    var apiResponse = JsonConvert.DeserializeObject<ProductApiResponse>(jsonString);
                    saleProducts = apiResponse?.Products ?? new List<ProductDisplayModel>();
                }

                // 3. Lấy sản phẩm cho danh mục "Sản Phẩm Nổi Bật" (IsHome = true, IsHot = true)
                var hotQuery = $"?isHome=true&isHot=true&page={page}&pageSize=-1";
                if (!string.IsNullOrEmpty(searchString))
                    hotQuery += $"&searchString={searchString}";
                if (categoryId.HasValue && categoryId.Value > 0)
                    hotQuery += $"&categoryId={categoryId}";
                if (!string.IsNullOrEmpty(sortOrder))
                    hotQuery += $"&sortOrder={sortOrder}";

                var hotResponse = await _httpClient.GetAsync($"api/APIpro{hotQuery}");
                List<ProductDisplayModel> hotProducts = new List<ProductDisplayModel>();
                if (hotResponse.IsSuccessStatusCode)
                {
                    var jsonString = await hotResponse.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Hot Products): {jsonString}");
                    var apiResponse = JsonConvert.DeserializeObject<ProductApiResponse>(jsonString);
                    hotProducts = apiResponse?.Products ?? new List<ProductDisplayModel>();
                }

                // Truyền dữ liệu vào View
                ViewBag.FeaturedProducts = featuredProducts;
                ViewBag.SaleProducts = saleProducts;
                ViewBag.HotProducts = hotProducts;
                ViewBag.SearchString = searchString;
                ViewBag.CategoryId = categoryId;
                ViewBag.SortOrder = sortOrder;

                // Lấy danh sách danh mục để hiển thị bộ lọc
                using (var db = new ProDBContext())
                {
                    var categories = db.ProductCategories.Where(c => c.IsActive).ToList();
                    ViewBag.Categories = new SelectList(categories, "Id", "Title", categoryId);

                    var brands = db.Brands.Where(b => b.IsActive).ToList() ?? new List<Brand>();
                    System.Diagnostics.Debug.WriteLine($"Số thương hiệu tìm thấy: {brands.Count}");
                    ViewBag.Brands = brands; // Truyền danh sách thương hiệu vào ViewBag
                }

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Index: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return Content(@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8' />
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <title>Lỗi</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                        <style>
                            body { font-family: Arial, sans-serif; }
                            .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                        </style>
                    </head>
                    <body>
                        <div class='container my-6'>
                            <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                            <p class='text-gray-600 mb-4'>Có lỗi xảy ra: " + ex.Message + @". Vui lòng thử lại sau.</p>
                            <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                        </div>
                    </body>
                    </html>
                ", "text/html");
            }
        }

        public async Task<ActionResult> Details(int? id)
        {
            try
            {
                if (!id.HasValue)
                {
                    System.Diagnostics.Debug.WriteLine("Details: ID parameter is null.");
                    return Content(@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='utf-8' />
                            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                            <title>Lỗi</title>
                            <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                            <style>
                                body { font-family: Arial, sans-serif; }
                                .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                            </style>
                        </head>
                        <body>
                            <div class='container my-6'>
                                <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                                <p class='text-gray-600 mb-4'>Không tìm thấy ID sản phẩm. Vui lòng thử lại.</p>
                                <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                            </div>
                        </body>
                        </html>
                    ", "text/html");
                }

                var response = await _httpClient.GetAsync($"api/APIpro/{id.Value}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Details): {jsonString}");
                    var product = JsonConvert.DeserializeObject<ProductDisplayModel>(jsonString);

                    if (product == null)
                    {
                        System.Diagnostics.Debug.WriteLine("Product is null after deserialization.");
                        return Content(@"
                            <!DOCTYPE html>
                            <html>
                            <head>
                                <meta charset='utf-8' />
                                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                                <title>Lỗi</title>
                                <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                                <style>
                                    body { font-family: Arial, sans-serif; }
                                    .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                                </style>
                            </head>
                            <body>
                                <div class='container my-6'>
                                    <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                                    <p class='text-gray-600 mb-4'>Sản phẩm không tồn tại.</p>
                                    <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                                </div>
                            </body>
                            </html>
                        ", "text/html");
                    }

                    if (product.Images == null || !product.Images.Any())
                    {
                        System.Diagnostics.Debug.WriteLine("Product images are missing.");
                    }
                    if (product.ProductVariants == null || !product.ProductVariants.Any())
                    {
                        System.Diagnostics.Debug.WriteLine("Product variants are missing.");
                    }

                    ViewBag.Product = product;
                    return View();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"API Error (Details): Status Code {response.StatusCode}");
                    return Content(@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta charset='utf-8' />
                            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                            <title>Lỗi</title>
                            <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                            <style>
                                body { font-family: Arial, sans-serif; }
                                .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                            </style>
                        </head>
                        <body>
                            <div class='container my-6'>
                                <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                                <p class='text-gray-600 mb-4'>Không thể tải thông tin sản phẩm. Vui lòng thử lại sau.</p>
                                <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                            </div>
                        </body>
                        </html>
                    ", "text/html");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Details: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return Content(@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8' />
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <title>Lỗi</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                        <style>
                            body { font-family: Arial, sans-serif; }
                            .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                        </style>
                    </head>
                    <body>
                        <div class='container my-6'>
                            <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                            <p class='text-gray-600 mb-4'>Có lỗi xảy ra: " + ex.Message + @". Vui lòng thử lại sau.</p>
                            <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                        </div>
                    </body>
                    </html>
                ", "text/html");
            }
        }

        // Action tìm kiếm sản phẩm
        public async Task<ActionResult> Search(string query, int page = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(query))
                {
                    ViewBag.SearchQuery = query;
                    ViewBag.SearchResults = new List<ProductDisplayModel>();
                    return View();
                }

                // Gọi API để tìm kiếm sản phẩm
                var searchQuery = $"?searchString={Uri.EscapeDataString(query)}&page={page}&pageSize=-1";
                var response = await _httpClient.GetAsync($"api/APIpro{searchQuery}");

                List<ProductDisplayModel> searchResults = new List<ProductDisplayModel>();
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response (Search): {jsonString}");
                    var apiResponse = JsonConvert.DeserializeObject<ProductApiResponse>(jsonString);
                    searchResults = apiResponse?.Products ?? new List<ProductDisplayModel>();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"API Error (Search): Status Code {response.StatusCode}");
                }

                ViewBag.SearchQuery = query;
                ViewBag.SearchResults = searchResults;

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in Search: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return Content(@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='utf-8' />
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <title>Lỗi</title>
                        <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' rel='stylesheet' />
                        <style>
                            body { font-family: Arial, sans-serif; }
                            .container { max-width: 1200px; margin: 0 auto; padding: 20px; }
                        </style>
                    </head>
                    <body>
                        <div class='container my-6'>
                            <h2 class='text-2xl font-semibold text-red-600 mb-4'>Đã xảy ra lỗi</h2>
                            <p class='text-gray-600 mb-4'>Có lỗi xảy ra: " + ex.Message + @". Vui lòng thử lại sau.</p>
                            <a href='" + Url.Action("Index", "Home") + @"' class='inline-block bg-teal-500 text-white px-4 py-2 rounded hover:bg-teal-600'>Quay lại trang chủ</a>
                        </div>
                    </body>
                    </html>
                ", "text/html");
            }
        }
    }
}