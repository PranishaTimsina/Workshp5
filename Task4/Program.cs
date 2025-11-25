namespace Task4;

class Program
{
    static void Main()
    {
        Car car = new Car();
        Bike bike = new Bike();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
