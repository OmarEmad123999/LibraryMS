using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Models
{
    [Index(nameof(Name) , IsUnique = true)]
    public class Genre
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public List<Book>? Books { get; set; }
    }
}
