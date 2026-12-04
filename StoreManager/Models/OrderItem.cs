using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManager.Models // تأكد أن الـ namespace يطابق اسم مشروعك ومجلد Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "الكمية يجب أن تكون 1 على الأقل")]
       public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]

        public decimal UnitPrice { get; set; }
    }
}