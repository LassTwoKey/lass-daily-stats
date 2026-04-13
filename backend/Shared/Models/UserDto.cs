namespace Shared.Models
{
    public record UserDto(
        long TelegramId,
        string Username,
        string? FirstName,
        DateTime CreatedAt
    );

    public record CreateUserRequest(
        long TelegramId,
        string Username,
        string? FirstName
    );
}
