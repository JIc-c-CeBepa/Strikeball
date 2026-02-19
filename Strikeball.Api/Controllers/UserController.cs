using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Strikeball.Api.DTO;
using Strikeball.Api.Requests;
using StrikeBall.Core.Model;
using System;





namespace ApiStr
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly StrikeballContext _db = new();
        private readonly PasswordHasher<User> _hasher = new();

        [HttpGet("check-email")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email)
        {
            
            bool exists = await _db.Users.AnyAsync(u => u.Email == email);
            return Ok(exists);
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Strikeball.Api.DTO.RegisterRequest model)
        {

            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
                return Conflict(new { message = "Email уже зарегистрирован" });

            var user = new User
            {
                Email = model.Email,
            };

            user.Password = _hasher.HashPassword(user, model.Password);

            user.Photo = model.Photo;

            _db.Users.Add(user);
            await _db.SaveChangesAsync(); 

            
            var cart = new Cart
            {
                IdUser = user.IdUser,
            };

            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Пользователь зарегистрирован",
                user.IdUser,
                user.Email
            });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Strikeball.Api.DTO.LoginRequest model)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return Unauthorized(new { message = "Неверный email или пароль" });

            var result = _hasher.VerifyHashedPassword(user, user.Password, model.Password);

            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Неверный email или пароль" });

            return Ok(new { message = "Успешный вход", user.IdUser, user.Email, user.Nickname });
        }


        [HttpGet("userById")]
        public async Task<ActionResult<User>> GetUserById(int UserId)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.IdUser == UserId);  
        }

        [HttpGet("userByEmail")]
        public async Task<ActionResult<User>> userByEmail(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        [HttpPost("imageUser")]
        public async Task<ActionResult> SaveUserImage([FromForm] ImageLoadRequest imageLoadRequest)
        {
            if (imageLoadRequest.FormFile == null || imageLoadRequest.FormFile.Length == 0)
                return BadRequest("Файл не выбран.");

            using var ms = new MemoryStream();
            await imageLoadRequest.FormFile.CopyToAsync(ms);
            byte[] bytes = ms.ToArray();

            var user = StrikeballContext.Instance.Users.FirstOrDefault(u => u.IdUser == imageLoadRequest.UserId);
            if (user == null)
                return NotFound("Пользователь не найден.");

            user.Photo = bytes;
            await StrikeballContext.Instance.SaveChangesAsync();

            return Ok("Аватар успешно сохранён");
        }

        [HttpPost("redactUser")]
        public async Task<ActionResult> RedactUser([FromBody] RedactUserRequest userRequest)
        {
            User user = StrikeballContext.Instance.Users.FirstOrDefault(u => u.IdUser == userRequest.idUser);
            if (user == null) return BadRequest();

            if (await _db.Users.AnyAsync(u => u.Email == userRequest.Email))
                return Conflict(new { message = "Email уже зарегистрирован" });

            if (!String.IsNullOrWhiteSpace(userRequest.NickName))
            {
                user.Nickname = userRequest.NickName;
            }
            if (!String.IsNullOrWhiteSpace(userRequest.Email)) 
            {
                user.Email = userRequest.Email;
            }
            StrikeballContext.Instance.SaveChanges();
            return Ok();
        }


        [HttpPost("resetUserPass")]
        public async Task<ActionResult> resetUserPass([FromBody] RedctUserPassRequest userPassRequest)
        {
            try
            {
                User user = StrikeballContext.Instance.Users.FirstOrDefault(u => u.IdUser == userPassRequest.Id);
                user.Password = _hasher.HashPassword(user, userPassRequest.Password);
                StrikeballContext.Instance.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
            return Ok();
        }
    }
}
