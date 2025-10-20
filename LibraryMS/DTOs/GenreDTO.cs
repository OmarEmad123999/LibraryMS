using LibraryMS.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryMS.DTOs
{
    public class GenreDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public List<Book>? Books { get; set; }
    }
    public class CreateGenreDTO
    {
        [Required]
        public string Name { get; set; }
    }
}
