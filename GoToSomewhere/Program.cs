using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Newtonsoft.Json;
using System.Text;

public class Result
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Site_Url { get; set; }
    public string Location { get; set; }
    public string slug { get; set; }
    public string site_url { get; set; }
    public string country { get; set; }
    public string year { get; set; }
    public string description { get; set; }
}

public class ApiResponse
{
    public int Count { get; set; }
    public List<Result> Results { get; set; }
}

public class ApiService
{
    private readonly HttpClient _httpClient = new HttpClient();

    public async Task<ApiResponse> GetFromAPIAsync(string url)
    {
        var json = await _httpClient.GetStringAsync(url);
        return JsonConvert.DeserializeObject<ApiResponse>(json);
    }
}
class Program
{
    static Dictionary<long, string> userCities = new Dictionary<long, string>();
    static Dictionary<string, string> cityNames = new Dictionary<string, string>{
        { "msk", "Москва" },
        { "spb", "Санкт-Петербург" },
        { "kzn", "Казань" },
        { "ekb", "Екатеринбург" }
    };

    static async Task Main()
    {
        using var cts = new CancellationTokenSource();
        var bot = new TelegramBotClient("8307931321:AAFRG_3dHNv3Rnd7GWZdj4VXP8tQDBwH91M", cancellationToken: cts.Token);
        var me = await bot.GetMe();

        bot.OnError += OnError;
        bot.OnMessage += OnMessage;
        bot.OnUpdate += OnUpdate;

        Console.WriteLine($"@{me.Username} is runing... Press Enter to terminate");
        Console.ReadLine();
        cts.Cancel(); // stop the bot

        // method to handle errors in polling or in your OnMessage/OnUpdate code
        async Task OnError(Exception exception, HandleErrorSource source)
        {
            Console.WriteLine(exception); // just dump the exception to the console
        }

        // method that handle messages received by the bot:
        async Task OnMessage(Message msg, UpdateType type)
        {
            if (msg.Text != null)
            {
                string cityCode = userCities.ContainsKey(msg.From.Id) ? userCities[msg.From.Id] : "msk";
                Console.WriteLine($"User @{msg.From.Username}: {msg.Text}");
                if (msg.Text.ToLower() == "/start")
                {
                    await bot.SendMessage(msg.Chat, "Привет! Я бот GoToSomeWhere, помогу выбрать," +
                        "куда сходить на выходных!\nВыбери свой город из xsсписка:",
                        replyMarkup: GetButtons(),
                        messageEffectId: "5104841245755180586"// 🔥
                        );
                }
                if (msg.Text.ToLower() == "места" || msg.Text.ToLower() == "/places")
                {
                    var api = new ApiService();
                    var data = await api.GetFromAPIAsync($"https://kudago.com/public-api/v1.4/places/?lang=&location={cityCode}&order_by=-favorites_count&page_size=10");
                    var messageBuilder = new StringBuilder();
                    messageBuilder.AppendLine($"Результат поиска по городу: {cityNames[cityCode]}\n");

                    foreach (var place in data.Results)
                    {
                        var url = $"<a href=\"{place.site_url}\">Ссылка здесь.</a>";
                        messageBuilder.AppendLine($"{place.Title} | {place.Address} \n{url}\n");
                    }

                    string Totalmessage = messageBuilder.ToString();
                    await using Stream stream = File.OpenRead("./places.png");
                    await bot.SendPhoto(chatId: msg.Chat.Id,
                        photo: stream,
                        caption: Totalmessage,
                        parseMode: ParseMode.Html
                    );
                    //await bot.SendMessage(
                    //    chatId: msg.Chat.Id,
                    //    text: Totalmessage,
                    //    parseMode: ParseMode.Html,
                    //    linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true }
                    //);
                }
                if (msg.Text.ToLower() == "новости" || msg.Text.ToLower() == "/news")
                {
                    var api = new ApiService();
                    var data = await api.GetFromAPIAsync($"https://kudago.com/public-api/v1.2/news/?lang=&location={cityCode}&order_by=-favorites_count&page_size=10");
                    var messageBuilder = new StringBuilder();
                    messageBuilder.AppendLine($"Результат поиска по городу: {cityNames[cityCode]}\n");

                    foreach (var place in data.Results)
                    {
                        var url = $"<a href=\"https://kudago.com/all/news/{place.slug}\">Ссылка здесь.</a>";
                        messageBuilder.AppendLine($"{place.Title}.\n{url}\n");
                    }

                    string Totalmessage = messageBuilder.ToString();
                    //Console.WriteLine(Totalmessage);
                    await using Stream stream = File.OpenRead("./news.png");
                    await bot.SendPhoto(chatId: msg.Chat.Id,
                        photo: stream,
                        caption: Totalmessage,
                        parseMode: ParseMode.Html
                    );
                    //await bot.SendMessage(
                    //    chatId: msg.Chat.Id,
                    //    text: Totalmessage,
                    //    parseMode: ParseMode.Html,
                    //    linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true }
                    //);
                }
                if (msg.Text.ToLower() == "события" || msg.Text.ToLower() == "/events")
                {
                    //https://kudago.com/public-api/v1.2/events/?lang=&location=msk
                    var api = new ApiService();
                    var data = await api.GetFromAPIAsync($"https://kudago.com/public-api/v1.2/events/?lang=&location={cityCode}&order_by=-favorites_count&page_size=10");
                    var messageBuilder = new StringBuilder();
                    messageBuilder.AppendLine($"Результат поиска по городу: {cityNames[cityCode]}\n");

                    foreach (var place in data.Results)
                    {
                        var url = $"<a href=\"https://kudago.com/all/event/{place.slug}\">Ссылка здесь.</a>";
                        messageBuilder.AppendLine($"{place.Title}.\n{url}\n");
                    }

                    string Totalmessage = messageBuilder.ToString();
                    //Console.WriteLine(Totalmessage);

                    await using Stream stream = File.OpenRead("./events.png");
                    await bot.SendPhoto(chatId: msg.Chat.Id,
                        photo: stream,
                        caption: Totalmessage,
                        parseMode: ParseMode.Html
                    );

                    //await bot.SendMessage(
                    //    chatId: msg.Chat.Id,
                    //    text: Totalmessage,
                    //    parseMode: ParseMode.Html,
                    //    linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true }
                    //);
                }
                if (msg.Text.ToLower() == "фильмы" || msg.Text.ToLower() == "/movies")
                {
                    //https://kudago.com/public-api/v1.2/movies/?lang=&location=msk
                    var api = new ApiService();
                    var data = await api.GetFromAPIAsync($"https://kudago.com/public-api/v1.2/movies/?lang=&location={cityCode}&order_by=-favorites_count&fields=slug,title,country,description,year&page_size=10");
                    var messageBuilder = new StringBuilder();
                    messageBuilder.AppendLine($"Результат поиска по городу: {cityNames[cityCode]}\n");

                    foreach (var place in data.Results)
                    {
                        var url = $"<a href=\"https://kudago.com/movie/{place.slug}\">Ссылка здесь.</a>";
                        messageBuilder.AppendLine($"Название:{place.Title}\nСтрана: {place.country} | Год: {place.year}.\n" +
                            $"{url}\n");
                    }

                    string Totalmessage = messageBuilder.ToString();
                    //Console.WriteLine(Totalmessage);
                    //var msg1 = await bot.SendHtml(msg.Chat, Totalmessage);

                    await using Stream stream = File.OpenRead("./movies.png");
                    await bot.SendPhoto(chatId: msg.Chat.Id,
                        photo: stream,
                        caption: Totalmessage,
                        parseMode: ParseMode.Html
                    );

                    //await bot.SendMessage(
                    //    chatId: msg.Chat.Id,
                    //    text: Totalmessage,
                    //    parseMode: ParseMode.Html,
                    //    linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true }
                    //);

                }
            }

        }

        ReplyMarkup GetButtons()
        {
            var inlineKeyboard = new InlineKeyboardMarkup(
                new[]
                {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Москва", "button1"),
                InlineKeyboardButton.WithCallbackData("Санкт-Петербург", "button2"),
            },
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Казань", "button3"),
                InlineKeyboardButton.WithCallbackData("Екатеринбург", "button4"),
            }
                });

            return inlineKeyboard;
        }

        // method that handle other types of updates received by the bot:
        async Task OnUpdate(Update update)
        {
            if (update is { CallbackQuery: { } query })
            {
                string cityCode = query.Data switch
                {
                    "button1" => "msk",
                    "button2" => "spb",
                    "button3" => "kzn",
                    "button4" => "ekb",
                    _ => "msk"
                };

                userCities[query.From.Id] = cityCode;

                await bot.SendMessage(query.Message.Chat.Id, $"Ваш город: {cityNames[cityCode]}");
                var choice = query.Data;
                Console.WriteLine($"User {query.From} clicked on {query.Data} ({cityNames[cityCode]} - {cityCode})");
            }
        }
    }
}