using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace baitapbuoi5.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề sách là bắt buộc")]
        [StringLength(150)]
        public string Title { get; set; } = null!;

        [StringLength(150)]
        public string? Author { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá sách phải lớn hơn hoặc bằng 0")]
        public decimal? Price { get; set; }

        public string? Description { get; set; }

        [StringLength(100)]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        // Navigation property to Category
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}