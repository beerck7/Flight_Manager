using Spectre.Console;
using System.Linq;

public class PassengerController
{
    private readonly PassengerService _passengerService;

    public PassengerController(PassengerService passengerService)
    {
        _passengerService = passengerService;
    }

    public void ShowPassengers()
    {
        var passengers = _passengerService.GetAllPassengers();
        if (!passengers.Any())
        {
            AnsiConsole.MarkupLine("[red]Brak pasażerów w systemie.[/]");
            WaitForKey();
            return;
        }

        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.Title("[yellow]LISTA PASAŻERÓW[/]");

        table.AddColumn(new TableColumn("[blue]Imię i nazwisko[/]"));
        table.AddColumn(new TableColumn("[blue]Nr paszportu[/]").Centered());

        foreach (var p in passengers)
        {
            table.AddRow(p.FullName, p.PassportNumber);
        }

        AnsiConsole.Write(table);
        WaitForKey();
    }

    public void AddPassenger()
    {
        var passenger = new Passenger
        {
            FullName = AnsiConsole.Prompt(new TextPrompt<string>("[green]Podaj imię i nazwisko pasażera:[/]").Validate(name => !string.IsNullOrWhiteSpace(name) ? ValidationResult.Success() : ValidationResult.Error("[red]Imię i nazwisko nie może być puste![/]"))),
            PassportNumber = AnsiConsole.Prompt(new TextPrompt<string>("[green]Podaj numer paszportu:[/]").Validate(passport => !_passengerService.GetAllPassengers().Any(p => p.PassportNumber == passport) ? ValidationResult.Success() : ValidationResult.Error("[red]Pasażer z tym numerem paszportu już istnieje![/]")))
        };
        _passengerService.AddPassenger(passenger);
        AnsiConsole.MarkupLine("[green]Pasażer dodany pomyślnie![/]");
        WaitForKey();
    }

    private void WaitForKey()
    {
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
        Console.ReadKey(true);
    }
}