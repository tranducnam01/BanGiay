using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectBanHang.Models
{
    [Table("tb_ProductCategory")]
    public class ProductCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        [StringLength(255)]
        public string Icon { get; set; }

        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual ProductCategory ParentCategory { get; set; }

        public int DisplayOrder { get; set; }

        [StringLength(255)]
        public string SeoTitle { get; set; }
        public string SeoDescription { get; set; }
        public string SeoKeywords { get; set; }

        [StringLength(255)]
        public string Alias { get; set; }

        public bool IsActive { get; set; }

        [StringLength(50)]
        public string CreatedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string ModifiedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ModifiedDate { get; set; }

        [InverseProperty("ProductCategory")]
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}