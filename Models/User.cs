using System.ComponentModel.DataAnnotations;

namespace First_MVC_Project.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
