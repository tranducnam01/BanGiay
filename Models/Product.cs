using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing.Drawing2D;

namespace ProjectBanHang.Models
{
    [Table("tb_Product")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(50)]
        public string ProductCode { get; set; }

        public string Description { get; set; }
        public string Detail { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }
        public decimal? DiscountPercentage { get; set; }

        public bool IsHome { get; set; }
        public bool IsSale { get; set; }
        public bool IsFeature { get; set; }
        public bool IsHot { get; set; }

        public int ProductCategoryId { get; set; }
        [ForeignKey("ProductCategoryId")]
        public virtual ProductCategory ProductCategory { get; set; }

        public int? BrandId { get; set; }
        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

        [StringLength(255)]
        public string SeoTitle { get; set; }
        public string SeoDescription { get; set; }
        public string SeoKeywords { get; set; }

        [StringLength(50)]
        public string CreatedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string ModifiedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ModifiedDate { get; set; }

        [StringLength(255)]
        public string Alias { get; set; }

        public bool IsActive { get; set; }

        [InverseProperty("Product")]
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        [InverseProperty("Product")]
        public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

        [InverseProperty("Product")]
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        [InverseProperty("Product")]
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();

        [InverseProperty("Product")]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        [InverseProperty("Product")]
        public virtual ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
    }
}