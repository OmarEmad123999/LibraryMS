using System.ComponentModel.DataAnnotations;

namespace LibraryMS.DTOs
{
    public class MemberShipCardDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Required]
        public DateTime IssueDate { get; set; }
        [Required]
        public DateTime ExpirationDate { get; set; }
    }
    public class CreateMemberShipCardDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }
        [Required]
        public DateTime IssueDate { get; set; }
        [Required]
        public DateTime ExpirationDate { get; set; }
        [Required]
        public int UserId { get; set; }
    }
}
