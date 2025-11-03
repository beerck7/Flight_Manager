using Spectre.Console;
using System;
using System.Linq;

public class Menu
{
    private readonly FlightService _flightService;
    private readonly PassengerService _passengerService;
    private readonly ReservationService _reservationService;
    private readonly FlightController _flightController;
    private readonly PassengerController _passengerController;
    private readonly ReservationController _reservationController;

    public Menu(FlightService f, PassengerService p, ReservationService r)
    {
        _flightService = f;
        _passengerService = p;
        _reservationService = r;

        _flightController = new FlightController(_flightService);
        _passengerController = new PassengerController(_passengerService);
        _reservationController = new ReservationController(_reservationService, _flightService, _passengerService);

        LoadInitialData();
        SetupConsole();
    }

    private void SetupConsole()
    {
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
        }
        catch
        {
        }
    }

    public void Run()
    {
        ShowWelcomeScreen();

        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[blue]GŁÓWNE MENU:[/]")
                    .PageSize(15)
                    .HighlightStyle(Style.Parse("green"))
                    .AddChoices(new[]
                    {
                        "Zarządzanie lotami",
                        "Zarządzanie pasażerami",
                        "Rezerwacje",
                        "Mapa lotów",
                        "Raporty i statystyki",
                        "Zarządzanie danymi",
                        "Wyjście"

                    }));

            switch (choice)
            {
                case "Zarządzanie lotami":
                    ShowFlightManagementMenu();
                    break;
                case "Zarządzanie pasażerami":
                    ShowPassengerManagementMenu();
                    break;
                case "Rezerwacje":
                    ShowReservationMenu();
                    break;
                case "Mapa lotów":
                    ShowMapMenu();
                    break;
                case "Raporty i statystyki":
                    ShowReportsMenu();
                    break;
                case "Zarządzanie danymi":
                    ShowDataManagementMenu();
                    break;
                case "Wyjście":
                    if (ConfirmExit()) return;
                    break;
            }
        }
    }

    private void ShowWelcomeScreen()
    {
        Console.Clear();
        try
        {
            AnsiConsole.Write(new FigletText("FLIGHT MANAGER").Centered().Color(Color.Blue));
        }
        catch
        {
            AnsiConsole.MarkupLine("[blue]================================[/]");
            AnsiConsole.MarkupLine("[blue]        FLIGHT MANAGER      [/]");
            AnsiConsole.MarkupLine("[blue]================================[/]");
        }

        var panel = new Panel("[yellow]System zarządzania liniami lotniczymi[/]");
        panel.Border = BoxBorder.Double;
        panel.Padding = new Padding(2, 1, 2, 1);
        AnsiConsole.Write(panel);

        //WaitForKey("[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
    }

    private void ShowFlightManagementMenu()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\n[blue]ZARZĄDZANIE LOTAMI:[/]")
                .AddChoices(new[]
                {
                    "Lista wszystkich lotów",
                    "Dodaj nowy lot",
                    "Usuń lot",
                    "Wyszukaj lot po trasie",
                    "Loty z/do miasta",
                    "Loty opóźnione",
                    "Powrót"
                }));

        switch (choice)
        {
            case "Lista wszystkich lotów": _flightController.ShowFlights(); break;
            case "Dodaj nowy lot": _flightController.AddFlight(); break;
            case "Usuń lot": _flightController.RemoveFlight(); break;
            case "Wyszukaj lot po trasie": _flightController.SearchFlights(); break;
            case "Loty z/do miasta": ShowFlightsByCity(); break;
            case "Loty opóźnione": ShowDelayedFlights(); break;
        }
    }

    private void ShowPassengerManagementMenu()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\n[blue]ZARZĄDZANIE PASAŻERAMI:[/]")
                .AddChoices(new[]
                {
                    "Lista pasażerów",
                    "Dodaj pasażera",
                    "Powrót"
                }));

        switch (choice)
        {
            case "Lista pasażerów": _passengerController.ShowPassengers(); break;
            case "Dodaj pasażera": _passengerController.AddPassenger(); break;
        }
    }

    private void ShowReservationMenu()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\n[blue]REZERWACJE:[/]")
                .AddChoices(new[]
                {
                    "Lista rezerwacji",
                    "Utwórz rezerwację",
                    "Powrót"
                }));

        switch (choice)
        {
            case "Lista rezerwacji": _reservationController.ShowReservations(); break;
            case "Utwórz rezerwację": _reservationController.MakeReservation(); break;
        }
    }

    private void ShowMapMenu()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\n[blue]WIDOK MAPY:[/]")
                .AddChoices(new[]
                {
                "Aktywne połączenia",
                "Symulacja w czasie rzeczywistym",
                "Powrót"
                }));

        var mapView = new MapView(_flightService);

        switch (choice)
        {
            case "Aktywne połączenia":
                mapView.ShowMap();
                break;
            case "Symulacja w czasie rzeczywistym":
                mapView.ShowRealTimeSimulation();
                break;
        }
    }

    private void ShowReportsMenu()
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\n[blue]RAPORTY I STATYSTYKI:[/]")
                .AddChoices(new[]
                {
                    "Statystyki systemu",
                    "Najpopularniejsze trasy",
                    "Dostępność miejsc",
                    "Powrót"
                }));

        switch (choice)
        {
            case "Statystyki systemu": ShowStatistics(); break;
            case "Najpopularniejsze trasy": ShowPopularRoutes(); break;
            case "Dostępność miejsc": ShowSeatAvailability(); break;
        }
    }

    private void ShowDataManagementMenu()
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("\n[blue]ZARZĄDZANIE DANYMI:[/]")
            .AddChoices(new[]
            {
                "Zapisz dane",
                "Wczytaj dane",
                "Wyczyść dane",
                "Generuj dane",
                "Powrót"
            }));

    switch (choice)
    {
        case "Zapisz dane": SaveData(); break;
        case "Wczytaj dane": LoadData(); break;
        case "Wyczyść dane": ClearData(); break;
        case "Generuj dane": GenerateTestData(); break;
    }
}


private void GenerateTestData()
{
    if (AnsiConsole.Confirm("[yellow]Czy na pewno chcesz wygenerować nowe dane testowe?[/]\n[grey]Obecne dane zostaną zastąpione.[/]"))
    {
        _flightService.GetAll().Clear();
        _passengerService.GetAllPassengers().Clear();
        _reservationService.GetAllReservations().Clear();
        
        DataGenerator.GenerateSampleData(_flightService, _passengerService, _reservationService);
        
        if (AnsiConsole.Confirm("[blue]Czy chcesz również wygenerować realistyczną sieć połączeń?[/]"))
        {
            DataGenerator.GenerateRealisticFlightNetwork(_flightService);
        }
    }
}

    private void ShowFlightsByCity()
    {
        var city = AnsiConsole.Ask<string>("[blue]Podaj nazwę miasta:[/]");
        var flights = _flightService.GetFlightsByCity(city);

        if (!flights.Any())
        {
            ShowError($"Brak lotów z/do miasta: {city}");
            WaitForKey();
            return;
        }

        PaginationService.DisplayPaginated(flights, $"LOTY Z/DO {city.ToUpper()}", (table, flight) =>
        {
            var isDeparture = flight.DepartureCity.Equals(city, StringComparison.OrdinalIgnoreCase);
            var direction = isDeparture ? "-> " + flight.ArrivalCity : "<- " + flight.DepartureCity;
            var type = isDeparture ? "[green]WYLOT[/]" : "[blue]PRZYLOT[/]";

            table.AddRow(
                flight.FlightNumber,
                type,
                direction,
                flight.DepartureTime.ToString("g"),
                flight.ArrivalTime.ToString("g"),
                $"{flight.AvailableSeats}",
                $"{flight.Status}"
            );
        });
    }

    private void ShowDelayedFlights()
    {
        var delayedFlights = _flightService.GetDelayedFlights();

        if (!delayedFlights.Any())
        {
            ShowSuccess("Brak opóźnionych lotów!");
            WaitForKey();
            return;
        }

        PaginationService.DisplayPaginated(delayedFlights, "OPOZNIONE LOTY", (table, flight) =>
        {
            table.AddRow(
                flight.FlightNumber,
                $"{flight.DepartureCity} -> {flight.ArrivalCity}",
                flight.DepartureTime.ToString("g"),
                flight.ArrivalTime.ToString("g"),
                $"[red]{flight.AvailableSeats}[/]",
                $"[yellow]{flight.Status}[/]"
            );
        });
    }

    private void ShowStatistics()
    {
        var flights = _flightService.GetAll();
        var passengers = _passengerService.GetAllPassengers();
        var reservations = _reservationService.GetAllReservations();

        var totalSeats = flights.Sum(f => f.AvailableSeats);
        var onTimeFlights = flights.Count(f => f.Status == "OnTime");
        var delayedFlights = flights.Count(f => f.Status == "Delayed");
        var cancelledFlights = flights.Count(f => f.Status == "Cancelled");

        var mostPopularRoute = flights
            .GroupBy(f => new { f.DepartureCity, f.ArrivalCity })
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        var mostFrequentPassenger = reservations
            .GroupBy(r => r.Passenger.PassportNumber)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        var panel = new Panel(
            $@"[bold]PODSTAWOWE STATYSTYKI[/]
            
Loty: {flights.Count}
   O czasie: {onTimeFlights}
   Opóźnione: {delayedFlights}  
   Anulowane: {cancelledFlights}
   
Pasażerowie: {passengers.Count}
Rezerwacje: {reservations.Count}
Dostępne miejsca: {totalSeats}

Najpopularniejsza trasa: {mostPopularRoute?.Key.DepartureCity} -> {mostPopularRoute?.Key.ArrivalCity} ({mostPopularRoute?.Count()} lotów)
Najczęstszy pasażer: {mostFrequentPassenger?.First().Passenger.FullName ?? "Brak"} ({mostFrequentPassenger?.Count()} rezerwacji)")
        {
            Header = new PanelHeader("[yellow]STATYSTYKI SYSTEMU[/]"),
            Border = BoxBorder.Rounded,
            Padding = new Padding(2, 1, 2, 1)
        };

        AnsiConsole.Write(panel);
        WaitForKey();
    }

    private void ShowPopularRoutes()
    {
        var popularRoutes = _flightService.GetAll()
            .GroupBy(f => new { f.DepartureCity, f.ArrivalCity })
            .Select(g => new {
                Route = $"{g.Key.DepartureCity} → {g.Key.ArrivalCity}",
                Count = g.Count()
            })
            .OrderByDescending(r => r.Count)
            .ToList();

        if (!popularRoutes.Any())
        {
            ShowError("Brak danych o lotach!");
            WaitForKey();
            return;
        }

        // UŻYJEMY PAGINATION SERVICE Z WŁASNĄ TABELĄ
        PaginationService.DisplayPaginated(popularRoutes, "NAJPOPULARNIEJSZE TRASY", (table, route) =>
        {
            var color = route.Count >= 5 ? "green" : route.Count >= 3 ? "yellow" : "blue";

            // DODAJEMY TYLKO 2 KOLUMNY - zgodnie z definicją tabeli dla niestandardowych typów
            table.AddRow(
                route.Route,
                $"[{color}]{route.Count}[/]"
            );
        });
    }

    private void ShowSeatAvailability()
    {
        var lowSeatFlights = _flightService.GetAll()
            .Where(f => f.AvailableSeats <= 5 && f.AvailableSeats >= 0) // Tylko loty z małą liczbą miejsc
            .OrderBy(f => f.AvailableSeats) // Sortuj od najmniejszej liczby miejsc
            .ToList();

        if (!lowSeatFlights.Any())
        {
            ShowSuccess("✅ Wszystkie loty mają wystarczającą liczbę miejsc!");
            WaitForKey();
            return;
        }

        // Użyj PAGINATION SERVICE z poprawną definicją kolumn
        PaginationService.DisplayPaginated(lowSeatFlights, "LOTY Z MAŁĄ LICZBĄ MIEJSC", (table, flight) =>
        {
            var seatColor = flight.AvailableSeats switch
            {
                0 => "red",
                <= 2 => "yellow",
                _ => "orange1"
            };

            var seatIcon = flight.AvailableSeats switch
            {
                0 => "🔴",
                <= 2 => "🟡",
                _ => "🟠"
            };

            var statusColor = flight.Status switch
            {
                "OnTime" => "green",
                "Delayed" => "yellow",
                "Cancelled" => "red",
                _ => "white"
            };

            // ✅ POPRAWNIE DODAJEMY DANE DO ODPOWIEDNICH KOLUMN
            table.AddRow(
                flight.FlightNumber,                                    // Numer
                flight.DepartureCity,                                  // Wylot
                flight.ArrivalCity,                                    // Przylot
                flight.DepartureTime.ToString("g"),                    // Odlot
                flight.ArrivalTime.ToString("g"),                      // Przylot
                $"{seatIcon} [{seatColor}]{flight.AvailableSeats}[/]", // Miejsca
                $"[{statusColor}]{flight.Status}[/]"                   // Status
            );
        });
    }

    private void SaveData()
    {
        try
        {
            JsonRepository.SaveToJson(_flightService.GetAll(), "flights.json");
            JsonRepository.SaveToJson(_passengerService.GetAllPassengers(), "passengers.json");
            JsonRepository.SaveToJson(_reservationService.GetAllReservations(), "reservations.json");
            ShowSuccess("Dane zapisane pomyślnie!");
        }
        catch (Exception ex)
        {
            ShowError($"Błąd zapisu: {ex.Message}");
        }
        WaitForKey();
    }

    private void LoadData()
    {
        try
        {
            var flights = JsonRepository.LoadFromJson<Flight>("flights.json");
            var passengers = JsonRepository.LoadFromJson<Passenger>("passengers.json");
            var reservations = JsonRepository.LoadFromJson<Reservation>("reservations.json");

            _flightService.GetAll().Clear();
            _passengerService.GetAllPassengers().Clear();
            _reservationService.GetAllReservations().Clear();

            flights?.ForEach(f => _flightService.AddFlight(f));
            passengers?.ForEach(p => _passengerService.AddPassenger(p));
            reservations?.ForEach(r => _reservationService.GetAllReservations().Add(r));

            ShowSuccess($"Załadowano: {flights?.Count ?? 0} lotów, {passengers?.Count ?? 0} pasażerów, {reservations?.Count ?? 0} rezerwacji");
        }
        catch (Exception ex)
        {
            ShowError($"Błąd wczytywania: {ex.Message}");
        }
        WaitForKey();
    }

    private void ClearData()
    {
        if (AnsiConsole.Confirm("[red]Czy na pewno chcesz wyczyścić wszystkie dane?[/]"))
        {
            _flightService.GetAll().Clear();
            _passengerService.GetAllPassengers().Clear();
            _reservationService.GetAllReservations().Clear();
            ShowSuccess("Wszystkie dane zostały wyczyszczone!");
        }
        WaitForKey();
    }

    private void ShowSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[green]✓ {message}[/]");
    }

    private void ShowError(string message)
    {
        AnsiConsole.MarkupLine($"[red]✗ {message}[/]");
    }

    private void ShowWarning(string message)
    {
        AnsiConsole.MarkupLine($"[yellow]! {message}[/]");
    }

    private void WaitForKey(string message = "Naciśnij dowolny klawisz, aby kontynuować...")
    {
        AnsiConsole.MarkupLine($"\n[grey]{message}[/]");
        Console.ReadKey(true);
    }

    private bool ConfirmExit()
    {
        return AnsiConsole.Confirm("[red]Czy na pewno chcesz wyjść z programu?[/]");
    }

    private void LoadInitialData()
    {
        try
        {
            var flights = JsonRepository.LoadFromJson<Flight>("flights.json");
            var passengers = JsonRepository.LoadFromJson<Passenger>("passengers.json");
            var reservations = JsonRepository.LoadFromJson<Reservation>("reservations.json");

            flights?.ForEach(f => _flightService.AddFlight(f));
            passengers?.ForEach(p => _passengerService.AddPassenger(p));
            reservations?.ForEach(r => _reservationService.GetAllReservations().Add(r));
        }
        catch
        {
        }
    }
}