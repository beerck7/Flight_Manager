using Spectre.Console;
using System;
using System.Linq;

public class ReservationController
{
    private readonly ReservationService _reservationService;
    private readonly FlightService _flightService;
    private readonly PassengerService _passengerService;

    public ReservationController(ReservationService reservationService, FlightService flightService, PassengerService passengerService)
    {
        _reservationService = reservationService;
        _flightService = flightService;
        _passengerService = passengerService;
    }

    public void ShowReservations()
    {
        var reservations = _reservationService.GetAllReservations();
        if (!reservations.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak rezerwacji w systemie.[/]");
            WaitForKey();
            return;
        }

        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.Title("[yellow]LISTA REZERWACJI[/]");
        table.AddColumn(new TableColumn("[blue]Lot[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Pasażer[/]"));
        table.AddColumn(new TableColumn("[blue]Paszport[/]").Centered());
        table.AddColumn(new TableColumn("[blue]Czas rezerwacji[/]").Centered());

        foreach (var r in reservations)
        {
            table.AddRow(
                r.FlightNumber,
                r.Passenger.FullName,
                r.Passenger.PassportNumber,
                r.ReservationTime.ToString("g")
            );
        }

        AnsiConsole.Write(table);
        WaitForKey();
    }

    public void MakeReservation()
    {
        var flights = _flightService.GetAll();
        if (!flights.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak lotów w systemie![/]");
            WaitForKey();
            return;
        }

        var passengers = _passengerService.GetAllPassengers();
        if (!passengers.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak pasażerów w systemie![/]");
            WaitForKey();
            return;
        }

        var flightNumber = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[green]Wybierz lot:[/]").PageSize(10).AddChoices(flights.Select(f => f.FlightNumber)));
        var flight = flights.First(f => f.FlightNumber == flightNumber);

        var passportNumber = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[green]Wybierz pasażera:[/]").PageSize(10).AddChoices(passengers.Select(p => p.PassportNumber)));
        var passenger = passengers.First(p => p.PassportNumber == passportNumber);

        try
        {
            _reservationService.MakeReservation(flight, passenger);
            AnsiConsole.MarkupLine("[green]Rezerwacja dokonana pomyślnie![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
        }

        WaitForKey();
    }

    private void WaitForKey()
    {
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
        Console.ReadKey(true);
    }
}