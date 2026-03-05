using System.ComponentModel.DataAnnotations;

namespace diplom.Server.DTO
{
    public class UserLoginDto
    {
        [EmailAddress]
        public string UserEmail { get; set; }


        public string UserPassword { get; set; }
    }
}
