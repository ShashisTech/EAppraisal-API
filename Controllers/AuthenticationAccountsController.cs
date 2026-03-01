using EAppraisalAPI.Dto;
using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EAppraisalAPI.Controllers
{

    [ApiController]
    [Route("api/v1/auth")]
    public class AuthenticationAccountsController : ControllerBase
    {
        private readonly EAppraisalDbContext _db;
        private readonly IConfiguration _config;

        public AuthenticationAccountsController(EAppraisalDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);

            if (user == null || !VerifyPassword(req.Password, user.PasswordHash))
            {
                if (user != null)
                {
                    user.FailedLoginAttempts++;
                    if (user.FailedLoginAttempts >= 3)
                    {
                        user.IsLocked = true;
                    }
                    await _db.SaveChangesAsync();
                }
                if (user != null && user.IsLocked)
                    return StatusCode(423, new { error = "account_locked" });
                return Unauthorized(new { error = "invalid_credentials" });
            }

            if (user.IsLocked)
                return StatusCode(423, new { error = "account_locked" });

            user.FailedLoginAttempts = 0;
            await _db.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresIn = 3600,
                Role = user.Role
            });
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            var inputHash = HashPassword(inputPassword);
            return inputHash == storedHash;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddSeconds(3600),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}







