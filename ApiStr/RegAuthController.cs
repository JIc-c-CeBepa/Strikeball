using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Strikeball.Model;
using System;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ApiStr
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegController : ControllerBase
    {
        private readonly StrikeballContext _db; 
        private readonly PasswordHasher<User> _hasher;
        

        public RegController(StrikeballContext db)
        {
            _db = db;
            _hasher = new PasswordHasher<User>();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            
            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
                return Conflict(new { message = "Email уже зарегистрирован" });

            
            var user = new User
            {
                Email = model.Email,
                Nickname = model.Nickname
            };

            
            user.Password = _hasher.HashPassword(user, model.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Пользователь зарегистрирован", user.IdUser, user.Email });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return Unauthorized(new { message = "Неверный email или пароль" });

            var result = _hasher.VerifyHashedPassword(user, user.Password, model.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Неверный email или пароль" });

            return Ok(new { message = "Успешный вход", user.IdUser, user.Email, user.Nickname });
        }
    }
}
