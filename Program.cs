using System;

class Program
{
    static void Main(string[] args)
    {
        var flightService = new FlightService();
        var passengerService = new PassengerService();
        var reservationService = new ReservationService();
        var menu = new Menu(flightService, passengerService, reservationService);
        menu.Run();
    }
}