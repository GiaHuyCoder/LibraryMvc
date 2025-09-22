using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LibraryMvc.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Người mượn")]
        public string BorrowerName { get; set; }

        [Required]
        [Display(Name = "Ngày mượn")]
        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; }

        [Required]
        [Display(Name = "Sách")]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Book? Book { get; set; }
    }
}
