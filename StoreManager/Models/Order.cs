using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManager.Models // تأكد أن الـ namespace يطابق اسم مشروعك ومجلد Models
{
    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "تاريخ الطلب")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "الإجمالي الكلي")]
        public decimal TotalAmount { get; set; }

        // علاقة One-to-Many: الطلب الواحد يحتوي على مجموعة من عناصر الطلب
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}