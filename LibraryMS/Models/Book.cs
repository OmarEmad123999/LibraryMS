using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Azure.Core.Pipeline;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace LibraryMS.Models
{
    [Index(nameof(Title),IsUnique = true)]
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required, MaxLength(300)]
        public string Description { get; set; }
        [Required]
        [Range(0,int.MaxValue)]
        public int CopiesAvailable { get; set; }
   
        public DateTime PublishedDate { get; set; }
        public List<Author> Authors { get; set; }
        [Required]
        public int GenreId { get; set; }
        [ForeignKey("GenreId")]
        public Genre genre { get; set; }
        public List<Borrowing> borrowings { get; set; }

    }
}
