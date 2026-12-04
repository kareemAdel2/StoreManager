using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManager.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "الاسم لازم يكون بين 2 و 100 حرف")]
        public string Name { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "سعر المنتج مطلوب")]
        [Range(0.01, 1000000, ErrorMessage = "السعر لازم يكون اكبر من الصفر")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(0, 1000000, ErrorMessage = "الكمية متنفعش تكون سالبة")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "برجاء اختيار القسم")]
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

    }
}