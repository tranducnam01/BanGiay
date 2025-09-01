using System;
using System.Collections.Generic;

namespace ProjectBanHang.Models
{
    public class ProductDisplayModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ProductCode { get; set; }
        public string Description { get; set; } // Thêm thuộc tính này
        public string Detail { get; set; } // Thêm thuộc tính này
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public bool IsSale { get; set; }
        public bool IsFeature { get; set; }
        public bool IsHome { get; set; }
        public bool IsHot { get; set; }
        public string ProductCategoryTitle { get; set; }
        public string BrandTitle { get; set; }
        public string DefaultImage { get; set; } // Hình ảnh mặc định (base64)
        public string SecondaryImage { get; set; } // Hình ảnh phụ (base64)
        public List<ProductImageDisplayModel> Images { get; set; } // Danh sách tất cả hình ảnh (dùng trong trang chi tiết)
        public List<ProductVariant> ProductVariants { get; set; } // Thêm thuộc tính này

        public ProductDisplayModel()
        {
            Images = new List<ProductImageDisplayModel>();
            ProductVariants = new List<ProductVariant>();
        }
    }

    public class ProductImageDisplayModel
    {
        public int Id { get; set; }
        public string ImageData { get; set; } // Chuỗi base64
        public bool IsDefault { get; set; }
    }

    public class Pagination
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }

    public class ProductApiResponse
    {
        public List<ProductDisplayModel> Products { get; set; }
        public Pagination Pagination { get; set; }
    }
}