using LibraryMS.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryMS.DTOs
{
    public class UserDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public List<Borrowing> borrowings { get; set; }
    }
    public class CreateUserDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
    }
}
