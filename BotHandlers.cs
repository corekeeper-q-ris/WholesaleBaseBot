using PRTelegramBot.Attributes;
using PRTelegramBot.Builders.Keyboard;
using PRTelegramBot.Interfaces;
using PRTelegramBot.Models;
using PRTelegramBot.Models.Enums;
using PRTelegramBot.Services.Messages;

namespace WholesaleBaseBot;

public enum PlanetCommand
{
    Mercury = 1,
    Venus = 2,
    Earth = 3,
    Mars = 4,
    Jupiter = 5,
    Saturn = 6,
    Uranus = 7,
    Neptune = 8
}

public static class BotHandlers
{
    [ReplyMenuHandler("/start")]
    public static async Task StartCommand(IBotContext context)
    {
        var keyboard = new InlineKeyboardBuilder()
            .AddButton(new InlineCallback("Меркурий", PlanetCommand.Mercury))
            .AddButton(new InlineCallback("Венера", PlanetCommand.Venus), newRow: true)
            .AddButton(new InlineCallback("Земля", PlanetCommand.Earth), newRow: true)
            .AddButton(new InlineCallback("Марс", PlanetCommand.Mars), newRow: true)
            .AddButton(new InlineCallback("Юпитер", PlanetCommand.Jupiter), newRow: true)
            .AddButton(new InlineCallback("Сатурн", PlanetCommand.Saturn), newRow: true)
            .AddButton(new InlineCallback("Уран", PlanetCommand.Uranus), newRow: true)
            .AddButton(new InlineCallback("Нептун", PlanetCommand.Neptune), newRow: true)
            .Build();

        var option = new OptionMessage();
        option.MenuInlineKeyboardMarkup = keyboard;

        string msg = "Солнечная система — список планет.\nВыберите планету, чтобы увидеть спутники:";
        await MessageSender.Send(context, msg, option);
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Mercury)]
    public static async Task HandleMercury(IBotContext context)
    {
        await SendSatellites(context, "Меркурий");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Venus)]
    public static async Task HandleVenus(IBotContext context)
    {
        await SendSatellites(context, "Венера");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Earth)]
    public static async Task HandleEarth(IBotContext context)
    {
        await SendSatellites(context, "Земля");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Mars)]
    public static async Task HandleMars(IBotContext context)
    {
        await SendSatellites(context, "Марс");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Jupiter)]
    public static async Task HandleJupiter(IBotContext context)
    {
        await SendSatellites(context, "Юпитер");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Saturn)]
    public static async Task HandleSaturn(IBotContext context)
    {
        await SendSatellites(context, "Сатурн");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Uranus)]
    public static async Task HandleUranus(IBotContext context)
    {
        await SendSatellites(context, "Уран");
    }

    [InlineCallbackHandler<PlanetCommand>(PlanetCommand.Neptune)]
    public static async Task HandleNeptune(IBotContext context)
    {
        await SendSatellites(context, "Нептун");
    }

    private static async Task SendSatellites(IBotContext context, string planetName)
    {
        if (!SatelliteData.Planets.TryGetValue(planetName, out var satellites))
        {
            await MessageSender.Send(context, "Данные не найдены.");
            return;
        }

        string msg;
        if (satellites.Count == 0)
        {
            msg = $"Планета: {planetName}\n\nСпутников не обнаружено.";
        }
        else
        {
            msg = $"Планета: {planetName}\nСпутников: {satellites.Count}\n\n";
            for (int i = 0; i < satellites.Count; i++)
            {
                var s = satellites[i];
                msg += $"--- Спутник {i + 1} ---\n";
                msg += $"Название: {s.Name}\n";
                msg += $"Планета-хозяин: {s.HostPlanet}\n";
                msg += $"Дата открытия: {s.DiscoveryDate}\n";
                msg += $"Диаметр: {s.Diameter}\n";
                msg += $"Период обращения: {s.OrbitalPeriod}\n";
                msg += $"Примечание: {s.Note}\n\n";
            }
        }

        await MessageSender.Send(context, msg);
    }
}
