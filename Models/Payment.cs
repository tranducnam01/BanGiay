using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectBanHang.Models.Enum;

namespace ProjectBanHang.Models
{
    [Table("tb_Payment")]
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order CustomerOrder { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }
    }
}