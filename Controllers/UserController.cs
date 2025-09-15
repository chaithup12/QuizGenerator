using Microsoft.AspNetCore.Mvc;
using QuizGeneratorApi.Api.Models;
using QuizGeneratorApi.Api.MongoRepository;

namespace QuizGeneratorApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public UsersController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var existing = await _userRepo.GetByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest(new { error = "User already exists" });

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                FirstName = dto.FirstName ?? "",
                LastName = dto.LastName ?? ""
            };
            user.SetPassword(dto.Password);

            await _userRepo.CreateAsync(user);

            return Ok(new
            {
                message = "User created successfully",
                user = user.GetPublicProfile()
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null || !user.IsActive || !user.VerifyPassword(dto.Password))
                return Unauthorized(new { error = "Invalid credentials" });

            user.LastLogin = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user.Id!, user);

            return Ok(new
            {
                message = "Login successful",
                user = user.GetPublicProfile()
            });
        }
    }
}
