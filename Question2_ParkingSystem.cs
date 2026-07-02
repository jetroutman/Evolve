using System;
using System.Collections.Generic;

public abstract class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int NumberOfWheels { get; protected set; }
    public double Length { get; set; }
    public double Weight { get; set; }
    public int MaxPassengers { get; protected set; }
}

public class Car : Vehicle
{
    public Car()
    {
        NumberOfWheels = 4;
        MaxPassengers = 5;
    }
}

public class Motorcycle : Vehicle
{
    public Motorcycle()
    {
        NumberOfWheels = 2;
        MaxPassengers = 2;
    }
}

public class Bus : Vehicle
{
    public Bus()
    {
        NumberOfWheels = 6;
        MaxPassengers = 40;
    }
}

public abstract class ParkingLocation
{
    protected int TotalSpaces;
    protected List<Vehicle> ParkedVehicles = new List<Vehicle>();

    protected ParkingLocation(int totalSpaces)
    {
        TotalSpaces = totalSpaces;
    }

    public int AvailableSpaces => TotalSpaces - ParkedVehicles.Count;

    public abstract bool CanAccommodate(Vehicle vehicle);

    public virtual bool Park(Vehicle vehicle)
    {
        if (!CanAccommodate(vehicle) || AvailableSpaces == 0)
            return false;

        ParkedVehicles.Add(vehicle);
        return true;
    }
}

public class ParkingLot : ParkingLocation
{
    public ParkingLot(int totalSpaces) : base(totalSpaces) { }

    public override bool CanAccommodate(Vehicle vehicle) => true;
}

public class ParkingGarage : ParkingLocation
{
    private const double CompactWeightLimit = 1500;

    private int _compactSpaces;
    private int _compactSpacesUsed;

    public ParkingGarage(int normalSpaces, int compactSpaces) : base(normalSpaces)
    {
        _compactSpaces = compactSpaces;
    }

    public int AvailableCompactSpaces => _compactSpaces - _compactSpacesUsed;

    public override bool CanAccommodate(Vehicle vehicle)
    {
        return vehicle is Car || vehicle is Motorcycle;
    }

    public override bool Park(Vehicle vehicle)
    {
        if (!CanAccommodate(vehicle))
            return false;

        if (vehicle.Weight < CompactWeightLimit && AvailableCompactSpaces > 0)
        {
            _compactSpacesUsed++;
            ParkedVehicles.Add(vehicle);
            return true;
        }

        // Otherwise fall back to a normal space.
        if (AvailableSpaces > 0)
        {
            ParkedVehicles.Add(vehicle);
            return true;
        }

        return false; // no suitable space available
    }
}

public class Program
{
    public static void Main()
    {
        var lot = new ParkingLot(totalSpaces: 10);
        var garage = new ParkingGarage(normalSpaces: 5, compactSpaces: 3);

        var car = new Car { Make = "Toyota", Model = "Corolla", Weight = 1300, Length = 4.6 };
        var bus = new Bus { Make = "Blue Bird", Model = "Vision", Weight = 12000, Length = 12 };

        Console.WriteLine(lot.Park(bus));      // true  - lots take anything
        Console.WriteLine(garage.Park(bus));   // false - garages reject buses
        Console.WriteLine(garage.Park(car));   // true  - under 1500, takes compact space first
    }
}
