using Microsoft.AspNetCore.Identity;

namespace Strikeball.Api.DTO
{
    public class RegisterRequest
    {
        

        public string Email { get; set; }
        public string Password { get; set; }
        public byte[] Photo { get; set; } 

        
    }
}