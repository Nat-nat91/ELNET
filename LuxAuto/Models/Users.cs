using System.ComponentModel.DataAnnotations; //Allows basic database rule, murag katong Data Validation

namespace LuxAuto.Models
{
    public class Users
    {
        [Key]
        public int User_Id { get; set; }

        [Required]
        public required string Username { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        public required string Email { get; set; }

        public required string Profile_Picture { get; set; }

        public List<Transactions> Transaction { get; set; } = new();
    }
}
