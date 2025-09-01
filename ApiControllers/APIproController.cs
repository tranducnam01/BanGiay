using System;
using System.Linq;
using System.Web.Http;
using ProjectBanHang.Models;
using System.Data.Entity;

namespace ProjectBanHang.ApiControllers
{
    public class APIproController : ApiController
    {
        private readonly ProDBContext db = new ProDBContext();

        [HttpGet]
        [Route("api/APIpro")]
        public IHttpActionResult GetProducts(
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
                System.Diagnostics.Debug.WriteLine($"Received Parameters: searchString={searchString}, categoryId={categoryId}, sortOrder={sortOrder}, page={page}, pageSize={pageSize}, isHome={isHome}, isSale={isSale}, isHot={isHot}, priceRange={priceRange}, size={size}, brandId={brandId}");

                var query = db.Products
                    .Include(p => p.ProductCategory)
                    .Include(p => p.Brand)
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .Where(p => p.IsActive)
                    .AsQueryable();

                System.Diagnostics.Debug.WriteLine($"Initial product count: {query.Count()}");

                // Áp dụng lọc theo "Hiện ở trang chủ" (IsHome)
                if (isHome.HasValue)
                {
                    query = query.Where(p => p.IsHome == isHome.Value);
                    System.Diagnostics.Debug.WriteLine($"After IsHome filter ({isHome.Value}): {query.Count()} products");
                }

                // Áp dụng lọc theo "Đang khuyến mãi" (IsSale)
                if (isSale.HasValue)
                {
                    query = query.Where(p => p.IsSale == isSale.Value);
                    System.Diagnostics.Debug.WriteLine($"After IsSale filter ({isSale.Value}): {query.Count()} products");
                }

                // Áp dụng lọc theo "Sản phẩm hot" (IsHot)
                if (isHot.HasValue)
                {
                    query = query.Where(p => p.IsHot == isHot.Value);
                    System.Diagnostics.Debug.WriteLine($"After IsHot filter ({isHot.Value}): {query.Count()} products");
                }

                // Áp dụng tìm kiếm
                if (!string.IsNullOrEmpty(searchString))
                {
                    query = query.Where(p => p.Title.Contains(searchString) || p.ProductCode.Contains(searchString));
                    System.Diagnostics.Debug.WriteLine($"After searchString filter ({searchString}): {query.Count()} products");
                }

                // Áp dụng lọc theo danh mục
                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(p => p.ProductCategoryId == categoryId.Value);
                    System.Diagnostics.Debug.WriteLine($"After categoryId filter ({categoryId.Value}): {query.Count()} products");
                }

                // Áp dụng lọc theo giá (ưu tiên DiscountPrice, nếu không có thì dùng Price)
                if (!string.IsNullOrEmpty(priceRange))
                {
                    try
                    {
                        var range = priceRange.Split('-');
                        if (range.Length == 2)
                        {
                            decimal minPrice = decimal.Parse(range[0]);
                            var productsWithValidPrice = query.Where(p => p.Price != null).ToList();
                            var productsWithValidDiscountPrice = query.Where(p => p.DiscountPrice != null).ToList();
                            if (!productsWithValidPrice.Any() && !productsWithValidDiscountPrice.Any())
                            {
                                System.Diagnostics.Debug.WriteLine("No products with valid Price or DiscountPrice to filter by priceRange");
                            }
                            else
                            {
                                if (range[1] == "")
                                {
                                    System.Diagnostics.Debug.WriteLine($"Filtering products with Price >= {minPrice}");
                                    query = query.Where(p => (p.DiscountPrice != null && p.DiscountPrice >= minPrice) || (p.DiscountPrice == null && p.Price >= minPrice));
                                }
                                else
                                {
                                    decimal maxPrice = decimal.Parse(range[1]);
                                    System.Diagnostics.Debug.WriteLine($"Filtering products with Price between {minPrice} and {maxPrice}");
                                    query = query.Where(p => (p.DiscountPrice != null && p.DiscountPrice >= minPrice && p.DiscountPrice <= maxPrice) || (p.DiscountPrice == null && p.Price >= minPrice && p.Price <= maxPrice));
                                }
                                System.Diagnostics.Debug.WriteLine($"After priceRange filter ({priceRange}): {query.Count()} products");
                                if (query.Count() == 0)
                                {
                                    System.Diagnostics.Debug.WriteLine("No products match the price range. Check Price and DiscountPrice values.");
                                }
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Invalid priceRange format: {priceRange}");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error parsing priceRange '{priceRange}': {ex.Message}");
                    }
                }

                // Áp dụng lọc theo kích thước
                if (!string.IsNullOrEmpty(size))
                {
                    query = query.Where(p => p.ProductVariants.Any(v => v.Size == size));
                    System.Diagnostics.Debug.WriteLine($"After size filter ({size}): {query.Count()} products");
                }

                // Áp dụng lọc theo thương hiệu
                if (brandId.HasValue && brandId.Value > 0)
                {
                    var brandExists = db.Brands.Any(b => b.Id == brandId.Value && b.IsActive);
                    if (brandExists)
                    {
                        System.Diagnostics.Debug.WriteLine($"Filtering products with BrandId = {brandId}");
                        query = query.Where(p => p.BrandId == brandId.Value);
                        System.Diagnostics.Debug.WriteLine($"After brandId filter ({brandId.Value}): {query.Count()} products");
                        if (query.Count() == 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"No products found with BrandId = {brandId}. Check Product.BrandId values.");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"BrandId {brandId} does not exist or is not active");
                    }
                }

                // Áp dụng sắp xếp
                switch (sortOrder?.ToLower())
                {
                    case "price_asc":
                        query = query.OrderBy(p => p.DiscountPrice ?? p.Price); // Sắp xếp theo DiscountPrice nếu có, nếu không thì Price
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(p => p.DiscountPrice ?? p.Price); // Sắp xếp theo DiscountPrice nếu có, nếu không thì Price
                        break;
                    case "title_asc":
                        query = query.OrderBy(p => p.Title);
                        break;
                    case "title_desc":
                        query = query.OrderByDescending(p => p.Title);
                        break;
                    default:
                        query = query.OrderBy(p => p.Id);
                        break;
                }

                // Tính toán phân trang
                int totalItems = query.Count();
                int totalPages = 1;
                var productData = query;

                if (pageSize != -1)
                {
                    totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
                    System.Diagnostics.Debug.WriteLine($"Pagination: TotalItems={totalItems}, PageSize={pageSize}, TotalPages={totalPages}");
                    productData = query
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize);
                }

                var productList = productData
                    .Select(p => new
                    {
                        p.Id,
                        p.Title,
                        p.ProductCode,
                        p.Description,
                        p.Detail,
                        p.Price,
                        p.DiscountPrice,
                        p.DiscountPercentage,
                        p.IsSale,
                        p.IsHome,
                        p.IsHot,
                        ProductCategoryTitle = p.ProductCategory.Title,
                        BrandTitle = p.Brand != null ? p.Brand.Title : null,
                        Images = p.ProductImages.Select(img => new
                        {
                            img.Id,
                            ImageData = img.ImageData,
                            img.IsDefault
                        }).ToList(),
                        ProductVariants = p.ProductVariants.Select(v => new
                        {
                            v.Size,
                            v.Color,
                            v.StockQuantity,
                            v.VariantPrice
                        }).ToList()
                    })
                    .ToList();

                // Áp dụng Convert.ToBase64String trên dữ liệu trong bộ nhớ
                var products = productList
                    .Select(p => new ProductDisplayModel
                    {
                        Id = p.Id,
                        Title = p.Title,
                        ProductCode = p.ProductCode,
                        Description = p.Description,
                        Detail = p.Detail,
                        Price = p.Price,
                        DiscountPrice = p.DiscountPrice,
                        DiscountPercentage = p.DiscountPercentage,
                        IsSale = p.IsSale,
                        IsHome = p.IsHome,
                        IsHot = p.IsHot,
                        ProductCategoryTitle = p.ProductCategoryTitle,
                        BrandTitle = p.BrandTitle,
                        DefaultImage = p.Images.FirstOrDefault(img => img.IsDefault) != null
                            ? Convert.ToBase64String(p.Images.FirstOrDefault(img => img.IsDefault).ImageData)
                            : null,
                        SecondaryImage = p.Images.FirstOrDefault(img => !img.IsDefault) != null
                            ? Convert.ToBase64String(p.Images.FirstOrDefault(img => !img.IsDefault).ImageData)
                            : (p.Images.FirstOrDefault(img => img.IsDefault) != null
                                ? Convert.ToBase64String(p.Images.FirstOrDefault(img => img.IsDefault).ImageData)
                                : null),
                        Images = p.Images.Select(img => new ProductImageDisplayModel
                        {
                            Id = img.Id,
                            ImageData = Convert.ToBase64String(img.ImageData),
                            IsDefault = img.IsDefault
                        }).ToList(),
                        ProductVariants = p.ProductVariants.Select(v => new ProductVariant
                        {
                            Size = v.Size,
                            Color = v.Color,
                            StockQuantity = v.StockQuantity,
                            VariantPrice = v.VariantPrice
                        }).ToList()
                    })
                    .ToList();

                // Tạo response với phân trang
                var response = new ProductApiResponse
                {
                    Products = products,
                    Pagination = new Pagination
                    {
                        CurrentPage = page,
                        PageSize = pageSize == -1 ? totalItems : pageSize,
                        TotalItems = totalItems,
                        TotalPages = totalPages
                    }
                };

                System.Diagnostics.Debug.WriteLine($"Final product count: {products.Count} products");

                return Ok(response);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetProducts: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("api/APIpro/{id}")]
        public IHttpActionResult GetProduct(int id)
        {
            try
            {
                var productData = db.Products
                    .Include(p => p.ProductCategory)
                    .Include(p => p.Brand)
                    .Include(p => p.ProductImages)
                    .Include(p => p.ProductVariants)
                    .Where(p => p.IsActive && p.Id == id)
                    .Select(p => new
                    {
                        p.Id,
                        p.Title,
                        p.ProductCode,
                        p.Description,
                        p.Detail,
                        p.Price,
                        p.DiscountPrice,
                        p.DiscountPercentage,
                        p.IsSale,
                        p.IsHome,
                        p.IsHot,
                        ProductCategoryTitle = p.ProductCategory.Title,
                        BrandTitle = p.Brand != null ? p.Brand.Title : null,
                        Images = p.ProductImages.Select(img => new
                        {
                            img.Id,
                            ImageData = img.ImageData,
                            img.IsDefault
                        }).ToList(),
                        ProductVariants = p.ProductVariants.Select(v => new
                        {
                            v.Size,
                            v.Color,
                            v.StockQuantity,
                            v.VariantPrice
                        }).ToList()
                    })
                    .FirstOrDefault();

                if (productData == null)
                {
                    return NotFound();
                }

                var product = new ProductDisplayModel
                {
                    Id = productData.Id,
                    Title = productData.Title,
                    ProductCode = productData.ProductCode,
                    Description = productData.Description,
                    Detail = productData.Detail,
                    Price = productData.Price,
                    DiscountPrice = productData.DiscountPrice,
                    DiscountPercentage = productData.DiscountPercentage,
                    IsSale = productData.IsSale,
                    IsHome = productData.IsHome,
                    IsHot = productData.IsHot,
                    ProductCategoryTitle = productData.ProductCategoryTitle,
                    BrandTitle = productData.BrandTitle,
                    DefaultImage = productData.Images.FirstOrDefault(img => img.IsDefault) != null
                        ? Convert.ToBase64String(productData.Images.FirstOrDefault(img => img.IsDefault).ImageData)
                        : null,
                    SecondaryImage = productData.Images.FirstOrDefault(img => !img.IsDefault) != null
                        ? Convert.ToBase64String(productData.Images.FirstOrDefault(img => !img.IsDefault).ImageData)
                        : (productData.Images.FirstOrDefault(img => img.IsDefault) != null
                            ? Convert.ToBase64String(productData.Images.FirstOrDefault(img => img.IsDefault).ImageData)
                            : null),
                    Images = productData.Images.Select(img => new ProductImageDisplayModel
                    {
                        Id = img.Id,
                        ImageData = Convert.ToBase64String(img.ImageData),
                        IsDefault = img.IsDefault
                    }).ToList(),
                    ProductVariants = productData.ProductVariants.Select(v => new ProductVariant
                    {
                        Size = v.Size,
                        Color = v.Color,
                        StockQuantity = v.StockQuantity,
                        VariantPrice = v.VariantPrice
                    }).ToList()
                };

                return Ok(product);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetProduct: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return InternalServerError(ex);
            }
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