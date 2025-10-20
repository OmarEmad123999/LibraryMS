using System.ComponentModel.DataAnnotations;

namespace LibraryMS.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [MaxLength(200)]
        public string? Bio { get; set; }
        public List<Book>? Books { get; set; }

    }
}
