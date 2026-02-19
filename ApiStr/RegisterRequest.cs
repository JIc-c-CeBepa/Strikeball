using Microsoft.AspNetCore.Identity;

namespace ApiStr
{
    public class RegisterRequest
    {
        public string LogIn { get; set; }
        public string Registration { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

        public string Nickname { get; set; }
    }
}