using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMvc.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên sách")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Tác giả")]

        public string Author { get; set; }

        [Display(Name = "Năm xuất bản")]
        [Range(1000, 3000)]
        public int Year { get; set; }

        [Display(Name = "Số lượng")]
        [Range(0, 1000)]
        public int Quantity { get; set; }

        [Display(Name = "Thể loại")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}
