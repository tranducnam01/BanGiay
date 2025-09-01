using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectBanHang.Models
{
    [Table("tb_Cart")]
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        [StringLength(128)]
        public string UserId { get; set; }
        //[ForeignKey("UserId")]
        //public virtual ProjectBanHang.Identity.AppUser User { get; set; }

        [StringLength(50)]
        public string CreatedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CreatedDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ModifiedDate { get; set; }

        [StringLength(50)]
        public string ModifiedBy { get; set; }

        [InverseProperty("Cart")]
        public virtual ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
    }
}