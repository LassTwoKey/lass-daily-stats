using Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        // Имитация БД — в реальном проекте используй EF Core
        private static readonly List<UserDto> _users = [];

        [HttpGet("{telegramId}")]
        [Authorize]
        public IActionResult GetUser(long telegramId)
        {
            var user = _users.FirstOrDefault(u => u.TelegramId == telegramId);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserRequest request)
        {
            var existing = _users.FirstOrDefault(u => u.TelegramId == request.TelegramId);
            if (existing is not null) return Ok(existing);

            var user = new UserDto(
                request.TelegramId,
                request.Username,
                request.FirstName,
                DateTime.UtcNow
            );
            _users.Add(user);
            return CreatedAtAction(nameof(GetUser), new { telegramId = user.TelegramId }, user);
        }
    }
}
