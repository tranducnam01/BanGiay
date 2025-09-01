using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ProjectBanHang.Models
{
    [Table("tb_Wishlist")]
    public class Wishlist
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

        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }
    }
}