using System.ComponentModel.DataAnnotations;

namespace LibraryMvc.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên thể loại")]

        public string Name { get; set; }

        public List<Book>? Books { get; set; }
    }
}
