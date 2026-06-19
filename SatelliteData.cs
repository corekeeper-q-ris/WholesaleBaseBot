namespace WholesaleBaseBot;

public static class SatelliteData
{
    public static readonly Dictionary<string, List<Satellite>> Planets = new()
    {
        ["Меркурий"] = new List<Satellite>(),
        ["Венера"] = new List<Satellite>(),
        ["Земля"] = new List<Satellite>
        {
            new()
            {
                Name = "Луна",
                HostPlanet = "Земля",
                DiscoveryDate = "Древность",
                Diameter = "3 474 км",
                OrbitalPeriod = "27,3 суток",
                Note = "Естественный спутник Земли"
            }
        },
        ["Марс"] = new List<Satellite>
        {
            new()
            {
                Name = "Фобос",
                HostPlanet = "Марс",
                DiscoveryDate = "1877 г.",
                Diameter = "22,4 км",
                OrbitalPeriod = "7 ч 39 мин",
                Note = "Ближайший спутник к планете"
            },
            new()
            {
                Name = "Деймос",
                HostPlanet = "Марс",
                DiscoveryDate = "1877 г.",
                Diameter = "12,4 км",
                OrbitalPeriod = "30 ч 18 мин",
                Note = "Малый нерегулярный спутник"
            }
        },
        ["Юпитер"] = new List<Satellite>
        {
            new()
            {
                Name = "Ио",
                HostPlanet = "Юпитер",
                DiscoveryDate = "1610 г.",
                Diameter = "3 643 км",
                OrbitalPeriod = "1,77 суток",
                Note = "Вулканически активный спутник"
            },
            new()
            {
                Name = "Европа",
                HostPlanet = "Юпитер",
                DiscoveryDate = "1610 г.",
                Diameter = "3 122 км",
                OrbitalPeriod = "3,55 суток",
                Note = "Возможно имеет подлёдный океан"
            },
            new()
            {
                Name = "Ганимед",
                HostPlanet = "Юпитер",
                DiscoveryDate = "1610 г.",
                Diameter = "5 268 км",
                OrbitalPeriod = "7,15 суток",
                Note = "Крупнейший спутник в Солнечной системе"
            },
            new()
            {
                Name = "Каллисто",
                HostPlanet = "Юпитер",
                DiscoveryDate = "1610 г.",
                Diameter = "4 821 км",
                OrbitalPeriod = "16,69 суток",
                Note = "Имеет самое старое покрытие"
            }
        },
        ["Сатурн"] = new List<Satellite>
        {
            new()
            {
                Name = "Титан",
                HostPlanet = "Сатурн",
                DiscoveryDate = "1655 г.",
                Diameter = "5 150 км",
                OrbitalPeriod = "15,95 суток",
                Note = "Имеет плотную атмосферу"
            },
            new()
            {
                Name = "Энцелад",
                HostPlanet = "Сатурн",
                DiscoveryDate = "1789 г.",
                Diameter = "504 км",
                OrbitalPeriod = "1,37 суток",
                Note = "Гейзеры на поверхности"
            },
            new()
            {
                Name = "Мимас",
                HostPlanet = "Сатурн",
                DiscoveryDate = "1789 г.",
                Diameter = "396 км",
                OrbitalPeriod = "0,94 суток",
                Note = "Похож на Звезду Смерти"
            }
        },
        ["Уран"] = new List<Satellite>
        {
            new()
            {
                Name = "Титания",
                HostPlanet = "Уран",
                DiscoveryDate = "1787 г.",
                Diameter = "1 578 км",
                OrbitalPeriod = "8,71 суток",
                Note = "Крупнейший спутник Урана"
            },
            new()
            {
                Name = "Оберон",
                HostPlanet = "Уран",
                DiscoveryDate = "1787 г.",
                Diameter = "1 523 км",
                OrbitalPeriod = "13,46 суток",
                Note = "Второй по величине спутник Урана"
            }
        },
        ["Нептун"] = new List<Satellite>
        {
            new()
            {
                Name = "Тритон",
                HostPlanet = "Нептун",
                DiscoveryDate = "1846 г.",
                Diameter = "2 707 км",
                OrbitalPeriod = "5,88 суток",
                Note = "Обратное обращение вокруг планеты"
            }
        }
    };
}
