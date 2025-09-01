using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ProjectBanHang.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Mã sản phẩm không được để trống")]
        public string ProductCode { get; set; }

        public string Description { get; set; }

        public string Detail { get; set; }

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public bool IsHome { get; set; }

        public bool IsSale { get; set; }

        public bool IsFeature { get; set; }

        public bool IsHot { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public int ProductCategoryId { get; set; } // Đổi sang int?

        public string ProductCategoryTitle { get; set; }

        [Required(ErrorMessage = "Thương hiệu không được để trống")]
        public int? BrandId { get; set; } // Đổi sang int?

        public string BrandTitle { get; set; }

        public string SeoTitle { get; set; }

        public string SeoDescription { get; set; }

        public string SeoKeywords { get; set; }

        public string Alias { get; set; }

        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public List<ProductImage> ProductImages { get; set; }

        public List<ProductVariant> ProductVariants { get; set; }

        public List<HttpPostedFileBase> ImageFiles { get; set; }

        public ProductViewModel()
        {
            ProductImages = new List<ProductImage>();
            ProductVariants = new List<ProductVariant>();
            ImageFiles = new List<HttpPostedFileBase>();
        }
    }
}