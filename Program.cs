using PRTelegramBot.Builders;

namespace WholesaleBaseBot;

internal static class Program
{
    private const string DefaultBotToken = "8898984617:AAGRCW6DNiy56x8OgtQBcXEoXY1RDtB0e30";

    private static async Task Main()
    {
        var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");

        if (string.IsNullOrWhiteSpace(token))
        {
            token = DefaultBotToken;
        }

        var bot = new PRBotBuilder(token)
            .SetClearUpdatesOnStart(true)
            .Build();

        Console.WriteLine("Бот \"Спутники планет\" запущен. Для остановки нажмите Ctrl+C.");

        using var cancellationTokenSource = new CancellationTokenSource();
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
        };

        await bot.StartAsync(cancellationTokenSource.Token);

        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationTokenSource.Token);
        }
        catch (OperationCanceledException)
        {
            await bot.StopAsync(CancellationToken.None);
        }
    }
}
