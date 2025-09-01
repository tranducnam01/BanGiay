using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace ProjectBanHang.Models
{
    [Table("tb_Review")]
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [StringLength(128)]
        public string UserId { get; set; }
        //[ForeignKey("UserId")]
        //public virtual ProjectBanHang.Identity.AppUser User { get; set; }

        [StringLength(50)]
        public string UserName { get; set; }

        [StringLength(255)]
        public string FullName { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        public string Content { get; set; }

        [Range(1, 5)]
        public int Rate { get; set; }

        public bool IsApproved { get; set; }

        public string Reply { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReplyDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        [StringLength(255)]
        public string Avatar { get; set; }
    }
}   