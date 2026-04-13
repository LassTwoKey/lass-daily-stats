using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Bot.Services
{
    public class UpdateHandler(
    ITelegramBotClient bot,
    ApiClient apiClient,
    IConfiguration config)
    {
        public async Task HandleAsync(Update update, CancellationToken ct)
        {
            if (update.Message is { Text: { } text } message)
                await HandleMessageAsync(message, text, ct);
        }

        private async Task HandleMessageAsync(Message message, string text, CancellationToken ct)
        {
            var chatId = message.Chat.Id;
            var user = message.From!;

            // Регистрируем пользователя в API
            await apiClient.EnsureUserCreatedAsync(user.Id, user.Username ?? "unknown", user.FirstName);

            switch (text)
            {
                case "/start":
                    var miniAppUrl = config["MiniApp:Url"];
                    var keyboard = new InlineKeyboardMarkup(
                        InlineKeyboardButton.WithWebApp("🚀 Открыть приложение",
                            new WebAppInfo { Url = miniAppUrl! }));

                    await bot.SendMessage(
                        chatId,
                        $"Привет, {user.FirstName}! 👋\nНажми кнопку чтобы открыть Mini App.",
                        replyMarkup: keyboard,
                        cancellationToken: ct);
                    break;

                case "/help":
                    await bot.SendMessage(chatId,
                        "Доступные команды:\n/start — открыть Mini App\n/profile — мой профиль",
                        cancellationToken: ct);
                    break;

                case "/profile":
                    var profile = await apiClient.GetUserAsync(user.Id);
                    var profileText = profile is null
                        ? "Профиль не найден"
                        : $"👤 @{profile.Username}\nID: {profile.TelegramId}\nДата регистрации: {profile.CreatedAt:dd.MM.yyyy}";

                    await bot.SendMessage(chatId, profileText, cancellationToken: ct);
                    break;

                default:
                    await bot.SendMessage(chatId, "Не понял команду. Попробуй /help",
                        cancellationToken: ct);
                    break;
            }
        }
    }
}
