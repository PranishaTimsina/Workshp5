using OOPAssignment;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;

Console.WriteLine();
var myCar = new Car("Honda", 180, 5);
var myMotorcycle = new Motorcycle("Yamaha", 220, false);

Console.WriteLine();
myCar.Start();
myCar.DisplayInfo();
myCar.Stop();

Console.WriteLine();
myMotorcycle.Start();
myMotorcycle.DisplayInfo();
myMotorcycle.Stop();