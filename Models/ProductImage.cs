using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectBanHang.Models
{
    [Table("tb_ProductImage")]
    public class ProductImage
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public byte[] ImageData { get; set; } // Thay đổi từ string sang byte[] để lưu dữ liệu nhị phân

        public bool IsDefault { get; set; }
    }
}