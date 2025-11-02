using System;
using System.Collections.Generic;
using System.Linq;

public class FlightService
{
    private readonly List<Flight> _flights = new();

    public void AddFlight(Flight flight) => _flights.Add(flight);

    public void RemoveFlight(string flightNumber) => _flights.RemoveAll(f => f.FlightNumber == flightNumber);

    public List<Flight> GetAll() => _flights;

    public Flight? GetFlight(string flightNumber) => _flights.FirstOrDefault(f => f.FlightNumber == flightNumber);

    public List<Flight> Search(string departure, string arrival) => _flights.Where(f => f.DepartureCity.Equals(departure, StringComparison.OrdinalIgnoreCase) && f.ArrivalCity.Equals(arrival, StringComparison.OrdinalIgnoreCase)).ToList();

    public void UpdateFlightStatus(string flightNumber, string status)
    {
        var flight = _flights.FirstOrDefault(f => f.FlightNumber == flightNumber);
        if (flight != null)
        {
            flight.Status = status;
        }
    }

    public List<Flight> GetDelayedFlights() =>
        _flights.Where(f => f.Status == "Delayed").ToList();

    public List<Flight> GetCancelledFlights() =>
        _flights.Where(f => f.Status == "Cancelled").ToList();

    public List<Flight> GetFlightsByCity(string city) => _flights.Where(f => f.DepartureCity.Equals(city, StringComparison.OrdinalIgnoreCase) || f.ArrivalCity.Equals(city, StringComparison.OrdinalIgnoreCase)).ToList();

    public int GetTotalAvailableSeats() => _flights.Sum(f => f.AvailableSeats);

    public List<string> GetAllCities() => _flights.SelectMany(f => new[] { f.DepartureCity, f.ArrivalCity }).Distinct().ToList();
}