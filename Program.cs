#region Question 1  
//A
// Method Overloading:
// Having multiple methods with the same name but different parameters

// Method Overriding:
// Redefining a virtual method from the base class in a derived class using the override keyword

//B
// Static Binding:
// The method to be called is determined at compile time

// Dynamic Binding:
// The method to be called is determined at runtime based on the actual object type

#endregion
#region Question 2

// A) The sealed keyword prevents other classes from inheriting from the class

// B) A sealed class prevents inheritance while a sealed method prevents further overriding

// C) No, because the sealed keyword prevents derived classes from overriding the method again

#endregion
#region Part Two

Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

DeliveryCenter center = new DeliveryCenter();

center.CenterName = "Main Center";
center.Driver = driver;

StandardShipment standard = new StandardShipment(
    "SH001", "Laptop", 3, 80,
    new DeliveryAddress("Cairo", "Nasr City", 10));

ExpressShipment express = new ExpressShipment(
    "SH002", "Mobile Phone", 2, 60,
    new DeliveryAddress("Giza", "Haram", 15), 30);

InternationalShipment international = new InternationalShipment(
    "SH003", "Television", 8, 120,
    new DeliveryAddress("Berlin", "Main Street", 20),
    "Germany", 100);

center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

center.PrintAllShipments();

Console.WriteLine("Printing Using DeliveryHelper");

DeliveryHelper.PrintShipmentDetails(standard);
DeliveryHelper.PrintShipmentDetails(express);
DeliveryHelper.PrintShipmentDetails(international);

Console.WriteLine("Updating Weight");

Console.WriteLine($"Original Weight: {standard.Weight} KG");

standard.UpdateWeight(5);
Console.WriteLine($"Updated Weight: {standard.Weight} KG");

standard.UpdateWeight(5, 0.5m);
Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

Console.WriteLine("Printing Using Shipment[]");

Shipment[] shipments = { standard, express, international };

foreach (Shipment shipment in shipments)
{
    shipment.PrintShipment();
}

CompletedShipment completed = new CompletedShipment("SH004");
completed.PrintShipment();

PriorityInternationalShipment priority = new PriorityInternationalShipment(
    "SH005", "Computer", 4, 100,
    new DeliveryAddress("Berlin", "Main Street", 25),
    "Germany", 50);

priority.GenerateCustomsReport();

#endregion