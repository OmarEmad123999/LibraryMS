using LibraryMS.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LibraryMS.DTOs
{
    public class BookDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required, MaxLength(300)]
        public string Description { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int CopiesAvailable { get; set; }

        public DateTime PublishedDate { get; set; }
        public List<Author> Authors { get; set; }
        [Required]
        public int GenreId { get; set; }
        [ForeignKey("GenreId")]
        public Genre genre { get; set; }
        public List<Borrowing> borrowings { get; set; }
    }
    public class CreateBookDTO
    {
        [Required]
        public string Title { get; set; }
        [Required, MaxLength(300)]
        public string Description { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int CopiesAvailable { get; set; }

        public DateTime PublishedDate { get; set; }
        [Required]
        public int GenreId { get; set; }
         public IEnumerable<int> AuthorsIds { get; set; }
    }
}
