namespace Task4;

public abstract class Vehicle
{
    public abstract void StartEngine();
    public abstract void StopEngine();

    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started with key ignition");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped by turning key");
    }
}

public class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started with kicking start");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped by turn off switch");
    }
}