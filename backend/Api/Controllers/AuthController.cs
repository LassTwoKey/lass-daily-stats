using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IConfiguration config) : Controller
    {
        /// <summary>
        /// Принимает Telegram WebApp initData, проверяет подпись и возвращает JWT.
        /// </summary>
        [HttpPost("telegram")]
        public IActionResult TelegramAuth([FromBody] TelegramAuthRequest request)
        {
            if (!ValidateTelegramInitData(request.InitData, config["Telegram:BotToken"]!))
                return Unauthorized("Invalid initData");

            // Достаём user из initData
            var parsed = ParseInitData(request.InitData);
            if (!parsed.TryGetValue("user", out var userJson))
                return BadRequest("No user in initData");

            var tgUser = JsonSerializer.Deserialize<TelegramUser>(userJson)!;

            var token = GenerateJwt(tgUser.Id.ToString(), tgUser.Username ?? "");
            return Ok(new { token, user = tgUser });
        }

        private static bool ValidateTelegramInitData(string initData, string botToken)
        {
            var pairs = initData.Split('&')
                .Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0], p => Uri.UnescapeDataString(p[1]));

            if (!pairs.TryGetValue("hash", out var hash)) return false;

            var dataCheckString = string.Join("\n",
                pairs.Where(p => p.Key != "hash")
                     .OrderBy(p => p.Key)
                     .Select(p => $"{p.Key}={p.Value}"));

            using var hmacSecret = new HMACSHA256(Encoding.UTF8.GetBytes("WebAppData"));
            var secretKey = hmacSecret.ComputeHash(Encoding.UTF8.GetBytes(botToken));

            using var hmac = new HMACSHA256(secretKey);
            var computedHash = Convert.ToHexString(
                hmac.ComputeHash(Encoding.UTF8.GetBytes(dataCheckString))).ToLower();

            return computedHash == hash;
        }

        private Dictionary<string, string> ParseInitData(string initData) =>
            initData.Split('&')
                .Select(p => p.Split('=', 2))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0], p => Uri.UnescapeDataString(p[1]));

        private string GenerateJwt(string userId, string username)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: [new Claim("uid", userId), new Claim("username", username)],
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

public record TelegramAuthRequest(string InitData);
public record TelegramUser(long Id, string? Username, string? FirstName);
