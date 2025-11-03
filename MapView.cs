using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

public class MapView
{
    private readonly FlightService _flightService;
    private class CityInfo
    {
        public string Emoji { get; set; }
        public string Name { get; set; }

        public CityInfo(string emoji, string name)
        {
            Emoji = emoji;
            Name = name;
        }
    }

    private readonly Dictionary<string, CityInfo> _cities = new()
    {
        { "Warsaw", new CityInfo("PL", "Warszawa") },
        { "London", new CityInfo("GB", "Londyn") },
        { "Paris", new CityInfo("FR", "Paryż") },
        { "Berlin", new CityInfo("DE", "Berlin") },
        { "Madrid", new CityInfo("ES", "Madryt") },
        { "Rome", new CityInfo("IT", "Rzym") },
        { "New York", new CityInfo("US", "Nowy Jork") },
        { "Tokyo", new CityInfo("JP", "Tokio") },
        { "Dubai", new CityInfo("AE", "Dubaj") },
        { "Singapore", new CityInfo("SG", "Singapur") },
        { "Sydney", new CityInfo("AU", "Sydney") },
        { "Toronto", new CityInfo("CA", "Toronto") },
        { "Amsterdam", new CityInfo("NL", "Amsterdam") },
        { "Prague", new CityInfo("CZ", "Praga") },
        { "Vienna", new CityInfo("AT", "Wiedeń") },
        { "Moscow", new CityInfo("RU", "Moskwa") },
        { "Istanbul", new CityInfo("TR", "Stambuł") }
    };

    public MapView(FlightService flightService)
    {
        _flightService = flightService;
    }

    public void ShowMap()
    {
        Console.Clear();

        AnsiConsole.Write(
            new Panel("[yellow]✈️ LISTA AKTYWNYCH LOTÓW[/]")
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(1, 1, 1, 1)
            });

        var activeFlights = _flightService.GetAll()
            .Where(f => f.Status != "Cancelled" && f.DepartureTime > DateTime.Now)
            .OrderBy(f => f.DepartureTime)
            .ToList();

        if (!activeFlights.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak aktywnych lotów do wyświetlenia.[/]");
            WaitForKey();
            return;
        }

        // ✅ UŻYJ PAGINATION SERVICE - BĘDZIESZ MÓGŁ PRZEWIJAĆ STRZAŁKAMI!
        PaginationService.DisplayPaginated(activeFlights, "AKTYWNE POŁĄCZENIA", (table, flight) =>
        {
            var statusDisplay = flight.Status switch
            {
                "OnTime" => "[green]O CZASIE[/]",
                "Delayed" => "[yellow]OPÓŹNIONY[/]",
                "Cancelled" => "[red]ANULOWANY[/]",
                _ => $"[grey]{flight.Status}[/]"
            };

            var seatsDisplay = flight.AvailableSeats switch
            {
                0 => "[red]BRAK[/]",
                <= 5 => $"[orange1]{flight.AvailableSeats}[/]",
                _ => $"[green]{flight.AvailableSeats}[/]"
            };

            var departureCity = GetPolishCityName(flight.DepartureCity);
            var arrivalCity = GetPolishCityName(flight.ArrivalCity);

            table.AddRow(
                $"[bold]{flight.FlightNumber}[/]",
                departureCity,
                arrivalCity,
                $"{flight.DepartureTime:dd.MM.yy HH:mm}",
                $"{flight.ArrivalTime:dd.MM.yy HH:mm}",
                seatsDisplay,
                statusDisplay
            );
        });

        // Statystyki pokazują się PO zamknięciu paginacji (po naciśnięciu ESC)
        ShowFlightStatistics(activeFlights);
        ShowActiveRoutes(activeFlights);
        WaitForKey();
    }

    private string GetPolishCityName(string englishName)
    {
        var polishNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Warsaw", "Warszawa" },
        { "London", "Londyn" },
        { "Paris", "Paryż" },
        { "Berlin", "Berlin" },
        { "Madrid", "Madryt" },
        { "Rome", "Rzym" },
        { "New York", "Nowy Jork" },
        { "Tokyo", "Tokio" },
        { "Dubai", "Dubaj" },
        { "Singapore", "Singapur" },
        { "Sydney", "Sydney" },
        { "Toronto", "Toronto" },
        { "Amsterdam", "Amsterdam" },
        { "Prague", "Praga" },
        { "Vienna", "Wiedeń" },
        { "Moscow", "Moskwa" },
        { "Istanbul", "Stambuł" }
    };

        return polishNames.ContainsKey(englishName) ? polishNames[englishName] : englishName;
    }

    private string GetStatusDisplay(string status)
    {
        return status switch
        {
            "OnTime" => "[green]⌚ O czasie[/]",
            "Delayed" => "[yellow]⏰ Opóźniony[/]",
            "Cancelled" => "[red]❌ Anulowany[/]",
            _ => $"[grey]{status}[/]"
        };
    }

    private string GetTimeDisplay(DateTime departureTime)
    {
        var timeUntil = departureTime - DateTime.Now;

        if (timeUntil.TotalHours < 1)
            return $"[red]{departureTime:HH:mm}[/]";
        else if (timeUntil.TotalHours < 3)
            return $"[yellow]{departureTime:HH:mm}[/]";
        else
            return $"[green]{departureTime:HH:mm}[/]";
    }

    private string GetSeatsDisplay(int availableSeats)
    {
        return availableSeats switch
        {
            0 => "[red]✗ Brak[/]",
            <= 5 => $"[orange1]{availableSeats}⚠[/]",
            <= 15 => $"[yellow]{availableSeats}[/]",
            _ => $"[green]{availableSeats}✓[/]"
        };
    }

    private void ShowFlightStatistics(List<Flight> activeFlights)
    {
        var statsPanel = new Panel(GetStatsContent(activeFlights))
        {
            Header = new PanelHeader("[blue]📊 STATYSTYKI LOTÓW[/]"),
            Border = BoxBorder.Rounded
        };

        AnsiConsole.Write(statsPanel);
    }

    private string GetStatsContent(List<Flight> flights)
    {
        var totalFlights = flights.Count;
        var onTime = flights.Count(f => f.Status == "OnTime");
        var delayed = flights.Count(f => f.Status == "Delayed");
        var cancelled = flights.Count(f => f.Status == "Cancelled");
        var totalSeats = flights.Sum(f => f.AvailableSeats); // POPRAWIONE: AvailableSeats zamiast AvailableSeights
        var lowSeatFlights = flights.Count(f => f.AvailableSeats <= 5);

        return $@"[bold]Aktywne loty:[/] {totalFlights}
[green]O czasie:[/] {onTime} [grey]({GetPercentage(onTime, totalFlights)})[/]
[yellow]Opóźnione:[/] {delayed} [grey]({GetPercentage(delayed, totalFlights)})[/]
[red]Anulowane:[/] {cancelled} [grey]({GetPercentage(cancelled, totalFlights)})[/]
[bold]Dostępność miejsc:[/]
[green]Wolne miejsca:[/] {totalSeats}
[orange1]Lotów z małą liczbą miejsc:[/] {lowSeatFlights}";
    }

    private string GetPercentage(int value, int total)
    {
        if (total == 0) return "0%";
        return $"{(value * 100) / total}%";
    }

    private void ShowActiveRoutes(List<Flight> activeFlights)
    {
        var popularRoutes = activeFlights
            .GroupBy(f => new { f.DepartureCity, f.ArrivalCity })
            .Select(g => new {
                Route = $"{g.Key.DepartureCity} → {g.Key.ArrivalCity}",
                Count = g.Count(),
                Cities = g.Key
            })
            .OrderByDescending(r => r.Count)
            .Take(6)
            .ToList();

        if (!popularRoutes.Any()) return;

        var routesTable = new Table();
        routesTable.Border = TableBorder.Rounded;
        routesTable.Title = new TableTitle("[yellow]🏆 NAJPOPULARNIEJSZE TRASY[/]");

        routesTable.AddColumn(new TableColumn("[blue]Trasa[/]"));
        routesTable.AddColumn(new TableColumn("[blue]Loty[/]").Centered());
        routesTable.AddColumn(new TableColumn("[blue]Intensywność[/]").Centered());

        foreach (var route in popularRoutes)
        {
            var intensity = route.Count switch
            {
                >= 5 => "[green]🔴 Wysoka[/]",
                >= 3 => "[yellow]🟡 Średnia[/]",
                _ => "[blue]🟢 Niska[/]"
            };

            var departureEmoji = _cities.ContainsKey(route.Cities.DepartureCity) ? _cities[route.Cities.DepartureCity].Emoji : "🏢";
            var arrivalEmoji = _cities.ContainsKey(route.Cities.ArrivalCity) ? _cities[route.Cities.ArrivalCity].Emoji : "🏢";

            routesTable.AddRow(
                $"{departureEmoji} {route.Cities.DepartureCity} → {arrivalEmoji} {route.Cities.ArrivalCity}",
                $"[bold]{route.Count}[/]",
                intensity
            );
        }

        AnsiConsole.Write(routesTable);
    }

    public void ShowRealTimeSimulation()
    {
        Console.Clear();

        AnsiConsole.Write(
            new Panel("[yellow]✈️ SYMULACJA LOTÓW W CZASIE RZECZYWISTYM[/]")
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(1, 1, 1, 1)
            });

        var activeFlights = _flightService.GetAll().Where(f => f.Status != "Cancelled").ToList();

        if (!activeFlights.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak lotów do symulacji.[/]");
            WaitForKey();
            return;
        }

        AnsiConsole.MarkupLine("[grey]Symulacja rozpocznie się za 2 sekundy...[/]");
        Thread.Sleep(2000);

        for (int i = 0; i < 10; i++)
        {
            Console.Clear();
            AnsiConsole.Write(
                new Panel($"[yellow]✈️ SYMULACJA LOTÓW - {i + 1}/10s[/]")
                {
                    Border = BoxBorder.Rounded,
                    Padding = new Padding(1, 1, 1, 1)
                });

            ShowFlightProgress(activeFlights, i, 10);
            Thread.Sleep(1000);
        }

        AnsiConsole.MarkupLine("\n[green]✓ Symulacja zakończona![/]");
        WaitForKey();
    }

    private void ShowFlightProgress(List<Flight> flights, int currentStep, int totalSteps)
    {
        var progressTable = new Table();
        progressTable.Border = TableBorder.Simple;
        progressTable.AddColumn(new TableColumn("[blue]Lot[/]"));
        progressTable.AddColumn(new TableColumn("[blue]Trasa[/]"));
        progressTable.AddColumn(new TableColumn("[blue]Postęp[/]").Centered());
        foreach (var flight in flights.Take(12))
        {
            var progress = (currentStep * 100) / totalSteps;
            var progressBar = CreateProgressBar(progress);
            var departureEmoji = _cities.ContainsKey(flight.DepartureCity) ? _cities[flight.DepartureCity].Emoji : "🏢";
            var arrivalEmoji = _cities.ContainsKey(flight.ArrivalCity) ? _cities[flight.ArrivalCity].Emoji : "🏢";
            progressTable.AddRow(
                $"[bold]{flight.FlightNumber}[/]",
                $"{departureEmoji} → {arrivalEmoji}",
                progressBar
            );
        }
        AnsiConsole.Write(progressTable);
    }

    private string CreateProgressBar(int progress)
    {
        var bars = progress / 10;
        var bar = new string('█', bars) + new string('░', 10 - bars);
        return $"[green]{bar}[/] {progress}%";
    }

    private void WaitForKey()
    {
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby wrócić do menu...[/]");
        Console.ReadKey(true);
    }
}