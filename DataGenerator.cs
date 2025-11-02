using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;

public static class DataGenerator
{
    private static readonly Random random = new Random();

    // Listy danych do generowania
    private static readonly string[] Cities = new[]
    {
        "Warsaw", "London", "Paris", "Berlin", "Madrid", "Rome",
        "New York", "Tokyo", "Dubai", "Singapore", "Sydney", "Toronto",
        "Amsterdam", "Prague", "Vienna", "Budapest", "Moscow", "Istanbul"
    };

    private static readonly string[] Airlines = new[] { "LO", "LH", "BA", "AF", "KL", "AY", "LX" };

    private static readonly string[] FirstNames = new[]
    {
        "John", "Anna", "Michael", "Sarah", "Robert", "Emma", "David", "Olivia",
        "James", "Sophia", "Daniel", "Isabella", "Matthew", "Mia", "Christopher", "Charlotte",
        "Andrew", "Amelia", "Joshua", "Evelyn", "Thomas", "Abigail", "Joseph", "Harper"
    };

    private static readonly string[] LastNames = new[]
    {
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
        "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson",
        "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee", "Perez", "Thompson"
    };

    public static void GenerateSampleData(FlightService flightService, PassengerService passengerService, ReservationService reservationService)
    {
        Console.Clear();
        AnsiConsole.MarkupLine("[yellow]Generowanie danych testowych...[/]");

        GenerateFlights(flightService);
        GeneratePassengers(passengerService);
        GenerateReservations(flightService, passengerService, reservationService);

        AnsiConsole.MarkupLine("[green]✓ Dane testowe zostały wygenerowane pomyślnie![/]");
        AnsiConsole.MarkupLine("\n[grey]Naciśnij dowolny klawisz, aby kontynuować...[/]");
        Console.ReadKey(true);
    }

    private static void GenerateFlights(FlightService flightService)
    {
        var flights = new List<Flight>();
        int flightCount = random.Next(15, 21);

        for (int i = 0; i < flightCount; i++)
        {
            var flight = CreateRandomFlight();
            flights.Add(flight);
        }
        foreach (var flight in flights)
        {
            flightService.AddFlight(flight);
        }
        AnsiConsole.MarkupLine($"[grey]Wygenerowano {flights.Count} lotów[/]");
    }

    private static Flight CreateRandomFlight()
    {
        var departureCity = Cities[random.Next(Cities.Length)];
        var arrivalCity = Cities.Where(c => c != departureCity).ToArray()[random.Next(Cities.Length - 1)];

        var departureTime = DateTime.Now.AddDays(random.Next(1, 30)).AddHours(random.Next(0, 24)).AddMinutes(random.Next(0, 12) * 5);

        var flightDuration = TimeSpan.FromHours(random.Next(1, 12) + random.NextDouble());
        var arrivalTime = departureTime.Add(flightDuration);

        var airline = Airlines[random.Next(Airlines.Length)];
        var flightNumber = $"{airline}{random.Next(100, 999)}";

        var availableSeats = random.Next(0, 50);

        var status = availableSeats == 0 ? "Cancelled" : random.Next(100) < 10 ? "Delayed" : "OnTime";

        return new Flight
        {
            FlightNumber = flightNumber,
            DepartureCity = departureCity,
            ArrivalCity = arrivalCity,
            DepartureTime = departureTime,
            ArrivalTime = arrivalTime,
            AvailableSeats = availableSeats,
            Status = status
        };
    }

    private static void GeneratePassengers(PassengerService passengerService)
    {
        var passengers = new List<Passenger>();

        int passengerCount = random.Next(30, 41);

        for (int i = 0; i < passengerCount; i++)
        {
            var passenger = CreateRandomPassenger();
            passengers.Add(passenger);
        }

        foreach (var passenger in passengers)
        {
            passengerService.AddPassenger(passenger);
        }

        AnsiConsole.MarkupLine($"[grey]Wygenerowano {passengers.Count} pasażerów[/]");
    }

    private static Passenger CreateRandomPassenger()
    {
        var firstName = FirstNames[random.Next(FirstNames.Length)];
        var lastName = LastNames[random.Next(LastNames.Length)];
        var passportNumber = GeneratePassportNumber();
        return new Passenger
        {
            FullName = $"{firstName} {lastName}",
            PassportNumber = passportNumber
        };
    }

    private static string GeneratePassportNumber()
    {
        var letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var numbers = "0123456789";

        var passport = new char[9];

        passport[0] = letters[random.Next(letters.Length)];
        passport[1] = letters[random.Next(letters.Length)];

        for (int i = 2; i < 9; i++)
        {
            passport[i] = numbers[random.Next(numbers.Length)];
        }

        return new string(passport);
    }

    private static void GenerateReservations(FlightService flightService, PassengerService passengerService, ReservationService reservationService)
    {
        var flights = flightService.GetAll().Where(f => f.AvailableSeats > 0 && f.Status != "Cancelled").ToList();
        var passengers = passengerService.GetAllPassengers();

        if (!flights.Any() || !passengers.Any())
        {
            AnsiConsole.MarkupLine("[yellow]Brak dostępnych lotów lub pasażerów do rezerwacji[/]");
            return;
        }

        int reservationCount = random.Next(20, Math.Min(flights.Sum(f => f.AvailableSeats), passengers.Count));
        int createdReservations = 0;

        var usedCombinations = new HashSet<(string FlightNumber, string PassportNumber)>();

        while (createdReservations < reservationCount && usedCombinations.Count < flights.Count * passengers.Count)
        {
            var flight = flights[random.Next(flights.Count)];
            var passenger = passengers[random.Next(passengers.Count)];

            var combination = (flight.FlightNumber, passenger.PassportNumber);

            if (!usedCombinations.Contains(combination) && flight.AvailableSeats > 0)
            {
                try
                {
                    reservationService.MakeReservation(flight, passenger);
                    usedCombinations.Add(combination);
                    createdReservations++;
                }
                catch
                {
                }
            }
        }

        AnsiConsole.MarkupLine($"[grey]Wygenerowano {createdReservations} rezerwacji[/]");
    }

    public static void GenerateRealisticFlightNetwork(FlightService flightService)
    {
        var popularRoutes = new[]
        {
        ("Warsaw", "London"), ("Warsaw", "Paris"), ("Warsaw", "Berlin"),
        ("London", "Paris"), ("London", "Amsterdam"), ("Paris", "Berlin"),
        ("Berlin", "Prague"), ("Prague", "Vienna"), ("Madrid", "Rome"),
        
        ("London", "New York"), ("Paris", "New York"), ("Berlin", "New York"),
        ("London", "Toronto"), ("Paris", "Toronto"),
        
        ("London", "Dubai"), ("Paris", "Dubai"), ("London", "Istanbul"),
        ("Paris", "Istanbul"), ("London", "Tokyo"), ("Dubai", "Singapore"),
        
        ("Singapore", "Sydney"), ("Tokyo", "Sydney"),
        
        ("Tokyo", "New York"), ("Singapore", "New York")
    };

        foreach (var (from, to) in popularRoutes)
        {
            for (int i = 0; i < random.Next(1, 3); i++)
            {
                var flight = CreateRealisticFlight(from, to);
                flightService.AddFlight(flight);
            }
        }

        AnsiConsole.MarkupLine("[grey]Wygenerowano realistyczną sieć połączeń[/]");
    }

    private static Flight CreateRealisticFlight(string from, string to)
    {
        var airline = Airlines[random.Next(Airlines.Length)];
        var flightNumber = $"{airline}{random.Next(100, 999)}";

        var baseDeparture = DateTime.Today.AddDays(random.Next(1, 30));

        var departureTime = baseDeparture.AddHours(random.Next(6, 22)).AddMinutes(random.Next(0, 12) * 5);

        var flightHours = GetFlightDuration(from, to);
        var arrivalTime = departureTime.AddHours(flightHours);

        var availableSeats = random.Next(5, 50);
        var status = random.Next(100) < 5 ? "Delayed" : "OnTime";

        return new Flight
        {
            FlightNumber = flightNumber,
            DepartureCity = from,
            ArrivalCity = to,
            DepartureTime = departureTime,
            ArrivalTime = arrivalTime,
            AvailableSeats = availableSeats,
            Status = status
        };
    }

    private static double GetFlightDuration(string from, string to)
    {
        var distances = new Dictionary<string, double>
        {
            {"Warsaw-London", 2.5}, {"Warsaw-Paris", 2.0}, {"Warsaw-Berlin", 1.5},
            {"London-New York", 8.0}, {"London-Paris", 1.5}, {"London-Dubai", 7.0},
            {"Paris-New York", 8.5}, {"Paris-Tokyo", 12.0}, {"Paris-Singapore", 13.0},
            {"Berlin-London", 2.0}, {"Berlin-Paris", 1.5}, {"Berlin-Amsterdam", 1.0},
            {"New York-Tokyo", 14.0}, {"New York-London", 8.0}, {"New York-Paris", 8.5},
            {"Tokyo-Singapore", 7.0}, {"Tokyo-Sydney", 9.5}, {"Tokyo-Dubai", 10.0},
            {"Dubai-London", 7.0}, {"Dubai-Singapore", 7.5}, {"Dubai-Sydney", 13.0}
        };

        var key1 = $"{from}-{to}";
        var key2 = $"{to}-{from}";

        if (distances.ContainsKey(key1))
            return distances[key1];
        if (distances.ContainsKey(key2))
            return distances[key2];

        return random.Next(2, 10) + random.NextDouble();
    }
}