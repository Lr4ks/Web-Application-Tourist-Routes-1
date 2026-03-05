using System.ComponentModel.DataAnnotations;

namespace diplom.Server.DTO
{
    public class UserRegistrDto
    {
        public int UserId { get; set; }

        public string FIO { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string UserPassword { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string UserEmail { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        public string UserPhone { get; set; }


    }
}
