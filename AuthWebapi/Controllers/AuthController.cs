
using AuthWebapi.Data;
using AuthWebapi.DTOs;
using AuthWebapi.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context,
                              IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // ============================
        // REGISTER
        // ============================

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool usernameExists = await _context.Users
                .AnyAsync(x => x.Username == dto.Username);

            if (usernameExists)
                return BadRequest("Username already exists.");

            bool emailExists = await _context.Users
                .AnyAsync(x => x.Email == dto.Email);

            if (emailExists)
                return BadRequest("Email already exists.");

            User user = new User
            {
                Username = dto.Username,
                Email = dto.Email,

                // BCrypt Hash
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),

                Role = "User"
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok("User Registered Successfully.");
        }

        // ============================
        // LOGIN
        // ============================

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            User? user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Username == dto.UsernameOrEmail ||
                    x.Email == dto.UsernameOrEmail);

            if (user == null)
                return Unauthorized("Invalid Credentials");

            bool passwordValid = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            if (!passwordValid)
                return Unauthorized("Invalid Credentials");

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,user.Role)
            };

            SymmetricSecurityKey key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!));

            SigningCredentials credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(

                issuer: _configuration["Jwt:Issuer"],

                audience: _configuration["Jwt:Audience"],

                claims: claims,

                expires: DateTime.Now.AddHours(1),

                signingCredentials: credentials

                );

            string jwt =
                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                Message = "Login Successful",
                Token = jwt
            });
        }

        // ============================
        // PROFILE
        // ============================

        [Microsoft.AspNetCore.Authorization.Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok(new
            {
                Username = User.Identity?.Name,

                Claims = User.Claims.Select(x => new
                {
                    x.Type,
                    x.Value
                })
            });
        }

    }
}