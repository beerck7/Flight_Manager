using System.Collections.Generic;
using System.Linq;

public class PassengerService
{
    private readonly List<Passenger> _passengers = new();
    public void AddPassenger(Passenger p) => _passengers.Add(p);
    public Passenger GetPassenger(string passport) => _passengers.FirstOrDefault(p => p.PassportNumber == passport);
    public List<Passenger> GetAllPassengers() => _passengers;
}
