using System;
using System.Collections.Generic;
using System.Linq;

public class ReservationService
{
    private readonly List<Reservation> _reservations = new();

    public void MakeReservation(Flight flight, Passenger passenger)
    {
        if (flight.AvailableSeats <= 0)
            throw new Exception("Brak miejsc na tym locie!");

        _reservations.Add(new Reservation
        {
            FlightNumber = flight.FlightNumber,
            Passenger = passenger,
            ReservationTime = DateTime.Now
        });

        flight.AvailableSeats--;
    }

    public List<Reservation> GetReservationsByFlight(string flightNumber) =>
        _reservations.Where(r => r.FlightNumber == flightNumber).ToList();

    public List<Reservation> GetAllReservations() => _reservations;
}
