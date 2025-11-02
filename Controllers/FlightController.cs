using Spectre.Console;
using System;
using System.Linq;

public class FlightController
{
    private readonly FlightService _flightService;

    public FlightController(FlightService flightService)
    {
        _flightService = flightService;
    }

    public void ShowFlights()
    {
        var flights = _flightService.GetAll();
        PaginationService.DisplayPaginated(flights, "LISTA LOTÓW", (table, flight) =>
        {
            var statusColor = flight.Status switch
            {
                "OnTime" => "green",
                "Delayed" => "yellow",
                "Cancelled" => "red",
                _ => "white"
            };

            table.AddRow(
                flight.FlightNumber,
                flight.DepartureCity,
                flight.ArrivalCity,
                flight.DepartureTime.ToString("g"),
                flight.ArrivalTime.ToString("g"),
                $"[{(flight.AvailableSeats > 5 ? "green" : "red")}]{flight.AvailableSeats}[/]",
                $"[{statusColor}]{flight.Status}[/]"
            );
        });
    }

    public void AddFlight()
    {
        var flight = new Flight();
        flight.FlightNumber = AnsiConsole.Prompt(new TextPrompt<string>("[green]Podaj numer lotu:[/]").Validate(number => !_flightService.GetAll().Any(f => f.FlightNumber == number) ? ValidationResult.Success() : ValidationResult.Error("[red]Lot o tym numerze już istnieje![/]")));
        flight.DepartureCity = AnsiConsole.Ask<string>("[green]Miasto wylotu:[/]");
        flight.ArrivalCity = AnsiConsole.Ask<string>("[green]Miasto przylotu:[/]");
        flight.DepartureTime = AnsiConsole.Ask<DateTime>("[green]Czas odlotu (rrrr-mm-dd gg:mm):[/]");
        flight.ArrivalTime = AnsiConsole.Ask<DateTime>("[green]Czas przylotu (rrrr-mm-dd gg:mm):[/]");
        flight.AvailableSeats = AnsiConsole.Prompt(new TextPrompt<int>("[green]Liczba dostępnych miejsc:[/]").ValidationErrorMessage("[red]Podaj poprawną liczbę![/]").Validate(seats => seats >= 0 ? ValidationResult.Success() : ValidationResult.Error("[red]Liczba miejsc nie może być ujemna![/]")));

        _flightService.AddFlight(flight);
        AnsiConsole.MarkupLine("[green]Lot dodany pomyślnie![/]");
        WaitForKey();
    }

    public void RemoveFlight()
    {
        var flights = _flightService.GetAll();
        if (!flights.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak lotów w systemie.[/]");
            WaitForKey();
            return;
        }

        var flightNumber = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[red]Wybierz lot do usunięcia:[/]")
                .AddChoices(flights.Select(f => f.FlightNumber)));

        _flightService.RemoveFlight(flightNumber);
        AnsiConsole.MarkupLine("[green]Lot usunięty pomyślnie![/]");
        WaitForKey();
    }

    public void SearchFlights()
    {
        var departure = AnsiConsole.Ask<string>("[blue]Miasto wylotu:[/]");
        var arrival = AnsiConsole.Ask<string>("[blue]Miasto przylotu:[/]");
        var results = _flightService.Search(departure, arrival);

        if (!results.Any())
        {
            AnsiConsole.MarkupLine("[red]Nie znaleziono lotów dla podanej trasy.[/]");
            WaitForKey();
            return;
        }

        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.Title($"[yellow]WYNIKI WYSZUKIWANIA: {departure} → {arrival}[/]");

        table.AddColumn(new TableColumn("[blue]Numer[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Wylot[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Przylot[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Odlot[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Przylot[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Miejsca[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Status[/]").Centered());

        foreach (var f in results)
        {
            var statusColor = f.Status switch
            {
                "OnTime" => "green",
                "Delayed" => "yellow",
                "Cancelled" => "red",
                _ => "white"
            };

            table.AddRow(
                f.FlightNumber,
                f.DepartureCity,
                f.ArrivalCity,
                f.DepartureTime.ToString("g"),
                f.ArrivalTime.ToString("g"),
                $"[{(f.AvailableSeats > 5 ? "green" : "red")}]{f.AvailableSeats}[/]",
                $"[{statusColor}]{f.Status}[/]"
            );
        }

        AnsiConsole.Write(table);
        WaitForKey();
    }

    private void WaitForKey()
    {
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
        Console.ReadKey(true);
    }
    public void ShowDelayedFlights()
    {
        var delayedFlights = _flightService.GetDelayedFlights();
        PaginationService.DisplayPaginated(delayedFlights, "OPÓŹNIONE LOTY", (table, flight) =>
        {
            table.AddRow(
                flight.FlightNumber,
                flight.DepartureCity,
                flight.ArrivalCity,
                flight.DepartureTime.ToString("g"),
                flight.ArrivalTime.ToString("g"),
                $"[red]{flight.AvailableSeats}[/]",
                $"[yellow]{flight.Status}[/]"
            );
        });
    }

    public void ShowFlightsByCity()
    {
        var city = AnsiConsole.Ask<string>("[blue]Podaj nazwę miasta:[/]");
        var flights = _flightService.GetFlightsByCity(city);

        PaginationService.DisplayPaginated(flights, $"LOTY Z/DO {city.ToUpper()}", (table, flight) =>
        {
            var isDeparture = flight.DepartureCity.Equals(city, StringComparison.OrdinalIgnoreCase);
            var direction = isDeparture ? "→ " + flight.ArrivalCity : "← " + flight.DepartureCity;

            table.AddRow(
                flight.FlightNumber,
                isDeparture ? "[green]Wylot[/]" : "[blue]Przylot[/]",
                direction,
                flight.DepartureTime.ToString("g"),
                flight.ArrivalTime.ToString("g"),
                $"{flight.AvailableSeats}",
                $"{flight.Status}"
            );
        });
    }
}
