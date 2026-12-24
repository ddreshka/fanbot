using Telegram.Bot;
using System.Text.Json;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using System.Collections;

string token = Environment.GetEnvironmentVariable("BOT_TOKEN") ?? throw new Exception("Переменная окружения BOT_TOKEN не задана!");

Host _bot = new Host(token);

Random random = new Random(DateTime.UtcNow.Millisecond);
string todayDate = DateTime.Now.ToString("dd.MM.yyyy");

string dataDir = Environment.GetEnvironmentVariable("DATA_DIR") ?? AppContext.BaseDirectory;
Directory.CreateDirectory(dataDir);

string playersFile = Path.Combine(dataDir, "players.json");
string logsFile = Path.Combine(dataDir, "logs.json");

string text0 = "Привет, бот создан с целью развлечения. Для просмотра доступных команд используйте /help ;)";
string text1 = "Команды пользователя:\n/admins - Список администрации\n/profile - Посмотреть профиль\n" +
                "/dick - Размер члена\n/store - Покупка колес\n" +
                "/balance - Узнать свой баланс\n/go - Крутить рулетки\n" +
                "/random - Тайный санта (нг2026)\n";
string userDo = "Действия над пользователем:\n• Пиздануть\n• Уебать\n• Ударить\n• Убить\n• Выебать\n• Изнасиловать\n• Дать в рот\n• Попустить";
string poshelnahuy = "CAACAgIAAxkBAANsaqj3N89JjzkirWnS82w8x-lbHbAAAi5_AAJJOVlLB4PmyH48AfU9BA";
long[] admins = {8193217286};
string[] users_admins = {"@smalyk9"};
string[] users_TainiSanta = {"lithium52", "Vladika_Nachalnika", "smalyk9", "bropav2"};
// string playersFile = "players.json";
List<Player> LoadPlayers()
{
    if (!File.Exists(playersFile))
        return new List<Player>();

    string json = File.ReadAllText(playersFile);
    return JsonSerializer.Deserialize<List<Player>>(json, new JsonSerializerOptions { IncludeFields = true }) ?? new List<Player>();
}
List<Player> players = LoadPlayers();


void SavePlayers(List<Player> list)
{
    var options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
    string json = JsonSerializer.Serialize(list, options);
    File.WriteAllText(playersFile, json);
}

_bot.Start();
_bot.OnMessage = _bot.OnMessage + balance + privetstvie + profile + glagols + AdminsCommands + menuRuletokFunc + menuRuletok + store + logs + TainiSanta;

await Task.Delay(Timeout.Infinite);



async void privetstvie(ITelegramBotClient client, Update update)
{

    if (update.Message?.Text == "/start")
    {
        
        await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, text0, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId} );
    }

    else if (update.Message?.Text == "пошел нахуй" || (update.Message?.Text == "Пошел нахуй" ))
    {
        await client.SendSticker(update.Message?.Chat.Id ?? 8193217286, poshelnahuy, replyParameters: new ReplyParameters {MessageId = update.Message?.ReplyToMessage?.MessageId}  );
    }

    switch(update.Message?.Text)
    {
        case "/help":
        case "/help@dotnetrun_free_bot":
            long tgid = Convert.ToInt64(update.Message?.From?.Id);
            if (admins.Contains(tgid))
            {
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "Команды администратора: \n/myid - Посмотреть свой TG ID\n/admins - Список администрации\n" +
                "/plus100 - Выдать 100 монет (тест)\n/bonus - Выдать по одному колесу\n" +
                "/addadmin - Выдать админку другому пользователю\n/stopbot - Остановка хостинга бота(приведет к критической потери БД)\n" +
                "/logs - Отправление логов в личные сообщения\n/logs - ЛОГИ (использовать в личных сообщениях)" + text1 + userDo, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
            }
            else
            {
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, text1, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
            }
            break;
        case "/dick":
        case "/dick@dotnetrun_free_bot":
            if (update.Message?.From?.Id == 1945242471)
            {
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "Паша блять, у тебя нету члена", replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
            }
            else 
            {
                Random ee3 = new Random();
                int dick = random.Next(1, 25);
                Console.WriteLine("[LOGS] У пользователя @" + update.Message?.From?.Username + " " + dick + " см.\n .");
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "У Вас "+ dick + " см.", replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
            }
            break;
        case "/admins":
            await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "Текущий список администрации: " + string.Join(", @", users_admins));
            break;
    }
}
async void glagols(ITelegramBotClient client, Update update)
{
                switch (update.Message?.Text)
            {
                case "Пиздануть":
                case "пиздануть":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " пизданул @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Уебать":
                case "уебать":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " уебал @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Ударить":
                case "ударить":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " ударил @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Убить":
                case "убить":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " убил @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Выебать":
                case "выебать":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " выебал @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Изнасиловать":
                case "изнасиловать":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " изнасиловал @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Дать в рот":
                case "дать в рот":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " дал на ротан @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
                case "Попустить":
                case "попустить":
                    await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "@"+ update.Message?.From?.Username + " попустил @" +  update.Message?.ReplyToMessage?.From?.Username, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                    break;
            }
}
async void profile(ITelegramBotClient client, Update update)
{
    if (update.Message?.Text == "/profile" || update.Message?.Text == "/profile@dotnetrun_free_bot")
    {
    Player currentPlayer = players.FirstOrDefault(p => p.id == update.Message?.From?.Id);
        int case1 = currentPlayer.case1;
        int case2 = currentPlayer.case2;
        int case3 = currentPlayer.case3;
        int coins = currentPlayer.coins;

        await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, 
        "[📅] Сегодняшнее число: " + todayDate + "\n" +
        "[🔰] Ваш баланс: " + coins + " монеток.\n" +
        "[🔰] Ваши колеса показаны снизу:\n" +
        "• [🎰] Обычные: " + case1 + "\n" +
        "• [💎] Особые: " + case2 + "\n" +
        "• [🎲] Рулетка 'Множитель': " + case3);
    }
}
async void AdminsCommands(ITelegramBotClient client, Update update)
{
    long userId = Convert.ToInt64(update.Message?.From?.Id);
    if (admins.Contains(userId))
    {
            // CommandsToDeveloper
        switch (update.Message?.Text)
        {
            case "/myid":
            case "/myid@dotnetrun_free_bot":
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "Твой TG ID: " + update.Message?.From?.Id, replyParameters: new ReplyParameters {MessageId = update.Message?.MessageId}  );
                break;

            case "/addadmin":
            case "/addadmin@dotnetrun_free_bot":
                string tguser = update.Message?.From?.Username ?? "без username" ;
                string tguserreply = update.Message?.ReplyToMessage?.From?.Username ?? "пользователя без username";
                long tgidreply = Convert.ToInt64(update.Message?.ReplyToMessage?.From?.Id);
                Array.Resize(ref admins, admins.Length + 1);
                admins[admins.Length - 1] = tgidreply;
                Array.Resize(ref users_admins, users_admins.Length + 1);
                users_admins[users_admins.Length - 1] = tguserreply;
                string addadmin = $"[LOGS] Администратор " + tguser + " добавил " + tguserreply + " в администрацию.\n" +
                                  $"[LOGS] Текущий список администрации: " + string.Join(", @", users_admins);
                // await File.AppendAllTextAsync("logs.json", addadmin + Environment.NewLine + Environment.NewLine);
                await File.AppendAllTextAsync(logsFile, addadmin + Environment.NewLine + Environment.NewLine);
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "Администратор " + tguser + " добавил " + tguserreply + " в администрацию.");
                break;

            case "/stopbot":
            case "/stopbot@dotnetrun_free_bot":
                await client.SendMessage(update.Message!.Chat.Id, "Хостинг останавливается администратором...", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
                Console.WriteLine("[LOGS] Хостинг останавливается администратором...");
                string stop = $"[LOGS] Хостинг останавливается администратором...\n" +
                              $"[LOGS] Username администратора: @{update.Message?.From?.Username}\n" +
                              $"[LOGS] Дата и время: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n";
                // await File.AppendAllTextAsync("logs.json", stop + Environment.NewLine + Environment.NewLine);
                await File.AppendAllTextAsync(logsFile, stop + Environment.NewLine + Environment.NewLine);
                await Task.Delay(1000);
                Environment.Exit(0);
                break;
            case "/bonus":
            case "/bonus@dotnetrun_free_bot":
                Player currentPlayer = players.FirstOrDefault(p => p.id == update.Message?.From?.Id);
                int case1 = currentPlayer.case1;
                int case2 = currentPlayer.case2;
                int case3 = currentPlayer.case3;
                int index = players.FindIndex(p => p.id == update.Message?.From?.Id);
                Player temp = players[index];            
                temp.case1 ++;
                temp.case2 ++;
                temp.case3 ++;
                players[index] = temp;
                SavePlayers(players);
                await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "+");
                break;
        }

    }

    else if (!admins.Contains(userId) && (update.Message?.Text == "/stopbot" || update.Message?.Text == "/addadmin" || update.Message?.Text == "/myid" ))
    {
        await client.SendMessage(update.Message?.Chat.Id ?? 8193217286, "У вас нет прав администратора.", replyParameters: new ReplyParameters { MessageId = update.Message?.MessageId });
    }
    
}
async void balance(ITelegramBotClient client, Update update)
{
    if (update.Message?.From != null)
{
    long userId = update.Message.From.Id;
    string username = update.Message.From.Username ?? update.Message.From.FirstName;

    if (!players.Any(p => p.id == userId))
    {
        players.Add(new Player
        {
            id = userId,
            username = username,
            coins = 0,
            case1 = 0,
            case2 = 0,
            case3 = 0,
            dick = 0
        });
        SavePlayers(players);
    }
}

    Player currentPlayer = players.FirstOrDefault(p => p.id == update.Message?.From?.Id);
    int bal = currentPlayer.coins;

    if (update.Message?.Text == "/balance" || update.Message?.Text == "/balance@dotnetrun_free_bot")
    {
        await client.SendMessage(update.Message.Chat.Id, "Ваш баланс: " + bal, replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
    }

    else if (update.Message?.Text == "/plus100" || update.Message?.Text == "/plus100@dotnetrun_free_bot")
    {
        int index = players.FindIndex(p => p.id == update.Message?.From?.Id);
        if (index != -1)
        {
            Player temp = players[index];            
            temp.coins += 100;
            players[index] = temp;
            
            SavePlayers(players);
            await client.SendMessage(update.Message.Chat.Id, "Успешно!", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        }
    }

        else if (update.Message?.Text != null && update.Message.Text.StartsWith("/give"))
    {
        string[] parts = update.Message.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 3 || !int.TryParse(parts[2], out int zapros))
        { 
            await client.SendMessage(update.Message.Chat.Id, "Неверный формат! Используйте: /give @username 100", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }
        else if (zapros <= 0)
        {
            await client.SendMessage(update.Message.Chat.Id, "Нельзя переводить отрицательное число монет или пустое кол-во.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        string peredachaUser = parts[1].TrimStart('@');

        int index = players.FindIndex(p => p.id == update.Message.From?.Id);
        int peredachaIndex = players.FindIndex(p => p.username == peredachaUser);

        if (index == -1 || peredachaIndex == -1)
        {
            await client.SendMessage(update.Message.Chat.Id, "Один из пользователей не найден в базе!", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        if (index == peredachaIndex)
        {
            await client.SendMessage(update.Message.Chat.Id, "Нельзя перевести монеты самому себе!", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        if (zapros <= players[index].coins)
        {
            Player temp = players[index];
            Player peredachaTemp = players[peredachaIndex];

            temp.coins -= zapros;
            peredachaTemp.coins += zapros;

            players[index] = temp;
            players[peredachaIndex] = peredachaTemp;

            SavePlayers(players);

            await client.SendMessage(update.Message.Chat.Id, $"Передача {zapros} монет пользователю @{peredachaUser} прошла успешно!", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        }
        else
        {
            await client.SendMessage(update.Message.Chat.Id, "Иди нахуй нищета, у тебя нету столько денег", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        }
    }
}
async void menuRuletokFunc(ITelegramBotClient client, Update update)
{
    if (update.CallbackQuery == null) return;

    var callback = update.CallbackQuery;
    long chatId = callback.Message!.Chat.Id;
    long userId = callback.From.Id;
    string data = callback.Data ?? "";

    await client.AnswerCallbackQuery(callback.Id);

    if (data is "menu_rul1" or "menu_rul2" or "menu_rul3")
    {
        string rulType = data.Replace("menu_", "");
        var keyboard = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("🎰 Крутить рулетку", $"spin_{rulType}"),
                InlineKeyboardButton.WithCallbackData("🎁 Список призов", $"priz_{rulType}")
            }
        });

        await client.SendMessage(chatId, "Выберите категорию вашего запроса:", replyMarkup: keyboard);
        return;
    }

    if (data.StartsWith("priz_"))
    {
        string prizText = data switch
        {
            "priz_rul1" => "• Иммунитет на строгий выговор\n• Иммунитет на устный выговор\n• Освобождение\n• Набор “Статус + баннер”\n• 200.000 ИВ\n• Подарок за 15 звезд",
            "priz_rul2" => "• Роспись от ГА\n• Подарок за 25 звезд\n• Набор “Уход с поста”\n• Набор “статус + баннер”\n• 500.000 ИВ",
            "priz_rul3" => "• х1.2\n• х1.4\n• х0.5\n• х0.75\n• х2\n• х3\n• х0.9",
            _ => "Призы не найдены"
        };

        await client.SendMessage(chatId, prizText);
        return;
    }

    if (data.StartsWith("spin_"))
    {
        int index = players.FindIndex(p => p.id == userId);
        if (index == -1)
        {
            await client.SendMessage(chatId, "Сначала напишите любое сообщение в чат, чтобы зарегистрироваться.");
            return;
        }

        Player player = players[index];

        bool hasCase = data switch
        {
            "spin_rul1" when player.case1 > 0 => player.case1-- > 0,
            "spin_rul2" when player.case2 > 0 => player.case2-- > 0,
            "spin_rul3" when player.case3 > 0 => player.case3-- > 0,
            _ => false
        };

        if (!hasCase)
        {
            await client.SendMessage(chatId, "❗️ERROR❗️ Недостаточно рулеток на балансе.");
            return;
        }

        players[index] = player;
        SavePlayers(players);

        string[] prizes = data switch
        {
            "spin_rul1" => new[]
            {
                "Подарок за 25 звезд",
                "Подарок за 50 звезд",
                "Подарок за 100 звезд",
                "Подарок за 15 звезд"
            },
            "spin_rul2" => new[]
            {
                "смаженка",
                "сосиска в тесте",
                "хуй с медом",
                "хуй с маслом",
                "хуй с вареньем"
            },
            "spin_rul3" => new[]
            {
                "Грудь: бабочка + жим гантелями в наклоне\nТрицепс: Косички из-под головы + разгибания в блоке\nБицепс: молотки + сгибания на бицепс в блоке\nПлечи: Махи на ср. дельту + махи на переднюю дельту\nПресс: молитва.",
                "Грудь: хаммер + жим гантелями в наклоне\nТрицепс: французский жим + разгибания в блоке\nБицепс: молотки + сгибания на бицепс в блоке\nПлечи: Махи на ср. дельту + махи на переднюю дельту\nПресс: молитва."
            },
            _ => Array.Empty<string>()
        };

        string winPrize = prizes[random.Next(prizes.Length)];
        await client.SendMessage(chatId, $"👾 Крутим барабан...\n🎉 Выпал приз: {winPrize}");
    }
}
async void menuRuletok (ITelegramBotClient client, Update update)
{
    if (update.Message?.Text == "/go" || update.Message?.Text == "/go@dotnetrun_free_bot")
    {
        var inlineKeyboard = new InlineKeyboardMarkup(
        [[
            InlineKeyboardButton.WithCallbackData("Первая рулетка", "menu_rul1"),
            InlineKeyboardButton.WithCallbackData("Вторая рулетка", "menu_rul2"),
            InlineKeyboardButton.WithCallbackData("Третья рулетка", "menu_rul3"),
        ],
        [
            InlineKeyboardButton.WithUrl("Связь с разработчику (VK)", "https://vk.com/id890704752"),
        ],
        [
            InlineKeyboardButton.WithUrl("Связь с разработчиком (TG)", "https://t.me/smalyk9"),
        ]]);
        await client.SendMessage(update.Message.Chat.Id, "Меню рулеток:",replyMarkup: inlineKeyboard);
    }
}
async void store (ITelegramBotClient client, Update update)
{
    if (update.Message?.Text == "/store" || update.Message?.Text == "/store@dotnetrun_free_bot")
    {
        long userId = update.Message.From?.Id ?? 0;
        Player currentPlayer = players.FirstOrDefault(p => p.id == userId);
        int bal = currentPlayer.coins;

        var inlineKeyboard = new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData("Первая рулетка (100 монет)", "buy_rul1"),
            ],
            [
                InlineKeyboardButton.WithCallbackData("Вторая рулетка (300 монет)", "buy_rul2"),
            ],
            [
                InlineKeyboardButton.WithCallbackData("Третья рулетка (500 монет)", "buy_rul3"),
            ]
        ]);

        await client.SendMessage(update.Message.Chat.Id, $"Привет, друг! Ты попал в раздел покупок. Твой текущий баланс: {bal}. Доступные товары на данный момент:", replyMarkup: inlineKeyboard);
    }

    var callback = update.CallbackQuery;
    if (callback?.Data == null) return;

    string data = callback.Data;
    if (!data.StartsWith("buy_")) return;

    long chatId = callback.Message?.Chat.Id ?? 0;
    long userIdCb = callback.From.Id;
    if (chatId == 0) return;

    int index = players.FindIndex(p => p.id == userIdCb);
    if (index == -1)
    {
        await client.SendMessage(chatId, "Сначала напиши любое сообщение в чат, чтобы зарегистрироваться.");
        return;
    }

    Player player = players[index];

    bool BuyCase(int price, ref int playerCase)
    {
        if (player.coins < price) return false;
        player.coins -= price;
        playerCase++;
        return true;
    }

    bool hasCoins = data switch
    {
        "buy_rul1" => BuyCase(100, ref player.case1),
        "buy_rul2" => BuyCase(300, ref player.case2),
        "buy_rul3" => BuyCase(500, ref player.case3),
        _ => false
    };

    if (!hasCoins)
    {
        await client.SendMessage(chatId, $"Недостаточно монет, @{player.username}. Иди соси бомжам.");
        return;
    }

    players[index] = player;
    SavePlayers(players);
    await client.SendMessage(chatId, $"Успешная покупка! @{player.username}");
}

async void logs(ITelegramBotClient client, Update update)
{
    if (update.Message?.Text == "/logs" || update.Message?.Text == "/logs@dotnetrun_free_bot")
    {
        long userId = Convert.ToInt64(update.Message.From?.Id);
        if (!admins.Contains(userId))
        {
            await client.SendMessage(update.Message.Chat.Id, "У вас нет прав администратора.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        if (!File.Exists(logsFile))
        {
            await client.SendMessage(update.Message.Chat.Id, "Файл logs.json не найден.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        await using var stream = File.OpenRead(logsFile);
        await client.SendMessage(update.Message.Chat.Id, "Команду можно использовать в личных сообщениях, если она использована в группе - повторите попытку в лс.",replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        await client.SendDocument(update.Message.From?.Id ?? 8193217286,
            document: InputFile.FromStream(stream, "logs.json"),
            caption: $"logs.json ({new FileInfo(logsFile).Length} байт)",
            replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
    }
}


async void TainiSanta(ITelegramBotClient client, Update update)
{
    string? text = update.Message?.Text;
    if (text == "/random" || text == "/random@dotnetrun_free_bot" || text != "/santa" || text != "/santa@dotnetrun_free_bot")
        return;

    if (update.Message?.Chat.Type != Telegram.Bot.Types.Enums.ChatType.Private)
    {
        await client.SendMessage(update.Message!.Chat.Id, "Команду /random нужно писать боту в личные сообщения.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        return;
    }

    string? username = update.Message.From?.Username ?? "";
    string me = username.Trim().TrimStart('@');
    List<string> participants = users_TainiSanta
        .Select(u => u.Trim().TrimStart('@'))
        .Where(u => !string.IsNullOrWhiteSpace(u))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    bool isParticipant = participants.Any(u => string.Equals(u, me, StringComparison.OrdinalIgnoreCase));
    if (!isParticipant)
    {
        await client.SendMessage(update.Message.Chat.Id, "Тебя нет в списке участников Тайного Санты.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        return;
    }

    string santaFile = Path.Combine(dataDir, "secretsanta.json");
    SecretSantaState state = LoadSantaState(santaFile);

    if (state.Remaining.Count == 0 && state.Assignments.Count == 0)
    {
        state.Remaining = participants.ToList();
        state.Assignments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        SaveSantaState(santaFile, state);
    }

    if (state.Assignments.TryGetValue(me, out string? already))
    {
        await client.SendMessage(update.Message.Chat.Id, $"Ты уже участвовал. Ты даришь подарок: @{already}", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        return;
    }

    List<string> candidates = state.Remaining
        .Where(u => !string.Equals(u, me, StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (candidates.Count == 0)
    {
        var swap = state.Assignments.FirstOrDefault(kvp => !string.Equals(kvp.Key, me, StringComparison.OrdinalIgnoreCase) && !string.Equals(kvp.Value, me, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(swap.Key))
        {
            string otherGiver = swap.Key;
            string otherReceiver = swap.Value;
            state.Assignments[otherGiver] = me;
            state.Assignments[me] = otherReceiver;
            state.Remaining.RemoveAll(u => string.Equals(u, me, StringComparison.OrdinalIgnoreCase));
            SaveSantaState(santaFile, state);
            try
            {
                var otherPlayer = players.FirstOrDefault(p => string.Equals(p.username, otherGiver, StringComparison.OrdinalIgnoreCase));
                if (otherPlayer.id != 0)
                {
                    await client.SendMessage(otherPlayer.id, $"Обновление Тайного Санты: теперь ты даришь подарок: @{me}");
                }
            }
            catch { }

            await client.SendMessage(update.Message.Chat.Id, $"Ты даришь подарок: @{otherReceiver}", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
            return;
        }

        await client.SendMessage(update.Message.Chat.Id, "Не получилось подобрать пару (остался только ты сам). Напиши админу.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        return;
    }

    string picked = candidates[random.Next(candidates.Count)];

    if (string.Equals(picked, me, StringComparison.OrdinalIgnoreCase))
    {
        await client.SendMessage(update.Message.Chat.Id, "Выпал ты сам. Повтори попытку: отправь /random ещё раз.", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
        return;
    }

    state.Assignments[me] = picked;
    state.Remaining.RemoveAll(u => string.Equals(u, picked, StringComparison.OrdinalIgnoreCase));
    SaveSantaState(santaFile, state);

    await client.SendMessage(update.Message.Chat.Id, $"Ты даришь подарок: @{picked}", replyParameters: new ReplyParameters { MessageId = update.Message.MessageId });
}

SecretSantaState LoadSantaState(string path)
{
    if (!File.Exists(path))
        return new SecretSantaState();

    try
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SecretSantaState>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new SecretSantaState();
    }
    catch
    {
        return new SecretSantaState();
    }
}

void SaveSantaState(string path, SecretSantaState state)
{
    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(state, options);
    File.WriteAllText(path, json);
}

public struct Player
{
    public long id;
    public string username;
    public int coins;
    public int case1;
    public int case2;
    public int case3;
    public int dick;
    public bool bonus;

}

public class SecretSantaState
{
    // Кто кому дарит (кто уже тянул -> кому дарит)
    public Dictionary<string, string> Assignments { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    // Кого ещё никто не вытянул (чтобы не попадались повторно)
    public List<string> Remaining { get; set; } = new();
}