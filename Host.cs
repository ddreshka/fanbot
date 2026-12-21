using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

public class Host
{
    public Action<ITelegramBotClient, Update>? OnMessage;
    private TelegramBotClient _bot;
    public Host(String token)
    {
        _bot = new TelegramBotClient(token);
    }
    public void Start()
    {
        _bot.StartReceiving(updateHandler, ErrorHandler);
        Console.WriteLine("[LOGS] Бот запущен");
    }

    private async Task ErrorHandler(ITelegramBotClient client, Exception exception, HandleErrorSource source, CancellationToken token)
    {
        Console.WriteLine("[LOGS] Error: " + exception.Message);
        await Task.CompletedTask;
    }

    private async Task updateHandler(ITelegramBotClient client, Update update, CancellationToken token)
    {
        string dataDir = Environment.GetEnvironmentVariable("DATA_DIR=/data") ?? AppContext.BaseDirectory;
        Directory.CreateDirectory(dataDir);

        string playersFile = Path.Combine(dataDir, "players.json");
        string logsFile = Path.Combine(dataDir, "logs.json");

        string Name = $"{update.Message?.Chat.FirstName} {update.Message?.Chat.LastName}";
        var chat = update.Message?.Chat;
        string user = update.Message?.Chat.Username ?? "юзернейма нету";
        if (chat?.Type == ChatType.Group || chat?.Type == ChatType.Supergroup)
        {
            Name = update.Message?.Chat.Title ?? "нету имени";
        }

        string logs = $"[LOGS] Username пользователя: @{update.Message?.From?.Username}\n" +
                    $"[LOGS] Telegram ID: {update.Message?.From?.Id}\n" +
                    $"[LOGS] Дата и время отправки: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n" +
                    $"[LOGS] Чат отправки (username): @{user}\n" +
                    $"[LOGS] Чат отправки (название): {Name}\n" +
                    $"[LOGS] Содержание сообщения/id стикера: {update.Message?.Text ?? update.Message?.Sticker?.FileId ?? "Фото/видео"}";
        await File.AppendAllTextAsync(logsFile, logs + Environment.NewLine + Environment.NewLine);

        OnMessage?.Invoke(client, update);
        await Task.CompletedTask;
    }
}