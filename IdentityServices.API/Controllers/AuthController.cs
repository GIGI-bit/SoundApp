using IdentityServices.API.DTOs;
using IdentityServices.Models;
using IdentityServices.Service.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace IdentityServices.API.Controllers
{
    //[EnableCors("corsapp")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenManager _jwtTokenManager;
        private readonly IUserService _userService;
        private readonly UserManager<User> _userManager;
        public AuthController(IUserService userService, IJwtTokenManager jwtTokenManager)
        {
            _userService = userService;
            _jwtTokenManager = jwtTokenManager;
        }

        
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignUpDto dto)
        {
            var existingUser = await _userService.GetAsync(u => u.Username == dto.UserName);
            if (existingUser != null)
            {
                return BadRequest(new { Status = "Error", Message = "Email already exists." });
            }

            var user = new User
            {
                Username = dto.UserName,
                Email = dto.Email,
                Firstname = dto.Firstname,
                Lastname = dto.Lastname,
                Image = "",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)

            };
            try
            {
                await _userService.AddAsync(user);
                var token = _jwtTokenManager.GenerateToken(dto.UserName,user.Id);
                return Ok(new { Status = "Success", Message = "User created successfully!", Token = token });


            }
            catch (Exception ex) { return Ok(ex); }



        }

        //[HttpOptions("signin")] // ✅ Handle OPTIONS preflight requests
        //public IActionResult Preflight()
        //{
        //    return NoContent(); // Respond with 204 No Content
        //}


        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] SignInDto dto)
        {
            try
            {
                var user = await _userService.GetAsync(u => u.Username == dto.Username);

                if (user == null)
                { return Unauthorized(new { message = "Invalid email or password"+ "TEST USER : " + user  + " DTO : " + dto.Username+" "+dto.Password + " ---------------------------------------" }); }
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
                Console.WriteLine();
                if (!isPasswordValid)
                {
                    return Unauthorized(new { message = "Invalid email or password"+ "TEST USER : " + user + " ISPASSWORD VALID: " + isPasswordValid + " DTO : " + dto + " ---------------------------------------" });
                }
                user.IsOnline = true;
                await _userService.UpdateAsync(user);
                string token = _jwtTokenManager.GenerateToken(user.Username,user.Id);

                return Ok(new { Token = token });


    
            }
            catch (Exception ex) { return BadRequest(ex); }
        }
        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            return Ok();
        }
        [Authorize]

        [HttpGet("currentUser")]
        public async Task<IActionResult> GetCurrentUserData()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return NotFound(new { Message = "user not found" });
            var user = await _userService.GetByIdAsync( userId);

            if (user == null)
            {
                return NotFound(new { Status = "Error", Message = "User not found!" });
            }

            return Ok(new
            {
                data =user.Firstname+" "+user.Lastname


            });
        }
        
    }
}
