using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;

namespace Bot.Services
{
    public class BotHostedService(
    ITelegramBotClient bot,
    IServiceScopeFactory scopeFactory,
    ILogger<BotHostedService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = [UpdateType.Message, UpdateType.CallbackQuery]
            };

            bot.StartReceiving(
                updateHandler: async (_, update, token) =>
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var handler = scope.ServiceProvider.GetRequiredService<UpdateHandler>();
                    await handler.HandleAsync(update, token);
                },
                errorHandler: (_, ex, _, _) =>
                {
                    logger.LogError(ex, "Telegram polling error");
                    return Task.CompletedTask;
                },
                receiverOptions: receiverOptions,
                cancellationToken: ct
            );

            logger.LogInformation("Bot started");
            await Task.Delay(Timeout.Infinite, ct);
        }
    }
}
