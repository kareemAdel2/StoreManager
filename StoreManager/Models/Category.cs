using System.ComponentModel.DataAnnotations;

namespace StoreManager.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage="اسم القسم مطلوب")]
        [StringLength(100,MinimumLength =2,ErrorMessage ="اسم القسم يجب ان يكون بين 2و200 حرف")]
       
        public string Name { get; set; } = string.Empty;
        [StringLength(100, MinimumLength = 2, ErrorMessage = "وصف يجب ان يكون بين 2و100 حرف")]
      
        public string? Description { get; set; }
        public ICollection<Product> products { get; set; } = new List<Product>();
    }
}
