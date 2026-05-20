using System.ComponentModel.DataAnnotations;

namespace baitapbuoi5.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(150)]
        public string CategoryName { get; set; } = null!;

        // Navigation property to Books
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
