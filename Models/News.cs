using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectBanHang.Models
{
    [Table("tb_News")]
    public class News
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        public string Summary { get; set; }
        public string Content { get; set; }

        [StringLength(255)]
        public string Image { get; set; }

        public int NewsCategoryId { get; set; }
        [ForeignKey("NewsCategoryId")]
        public virtual NewsCategory NewsCategory { get; set; }

        public bool IsPublished { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PublishedDate { get; set; }

        [StringLength(50)]
        public string Author { get; set; }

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
    }
}