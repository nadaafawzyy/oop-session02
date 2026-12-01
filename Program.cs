#region Part01:TheoreticalQuestions
//Question 1
/*a) 
 * class reference type 
 *  struct value type
 
 * class can inherit from other class
 * struct can't inherit from other struct
 
 * class default value = null 
 * struct default value = 0
 
 * class Complex objects with behavior
 * struct simple objects with data
 */
/*b)
 we can use inheritance to reuse code
 */


//Question 2
/*
a) Shipment 
b) ExpressShipment
c)The TrackingCode property from Shipment
d)- Code reusability ,Easier maintenance and you can read the code easily.
 */


#endregion

//Part 02 : Practical
#region Assignment-oop01
using oop_session02;
void separator()
{
    Console.WriteLine("#############################");
}


//DeliveryAddress address01 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
//DeliveryAddress address02 = address01;
//address02.City = "Alex";

//Console.WriteLine($"Original Address: {address01.GetFullAddress()}");
//Console.WriteLine($"Copied Address: {address02.GetFullAddress()}");
//separator();


DeliveryCenter center02 = new DeliveryCenter();
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");

    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine() ?? "";

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    Console.Write("Weight: ");
    decimal weight = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("Delivery Fee: ");
    decimal fee = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    Console.Write("Street: ");
    string street = Console.ReadLine() ?? "";

    Console.Write("Building Number: ");
    int building = int.Parse(Console.ReadLine() ?? "0");

    DeliveryAddress destination = new DeliveryAddress(city, street, building);
    Shipment newShipment = new Shipment(trackingCode, description, weight, fee, destination);

    if (center02.AddShipment(newShipment))
        Console.WriteLine("Shipment added successfully.");
    else
        Console.WriteLine("Delivery center is full.");
    separator();

}
separator();
    separator();
//Console.WriteLine("--- All Shipments ---");
//for (int i = 0; i < 3; i++)
//{
//    center02[i]?.PrintShipment();
//    separator();
    //}

    //Console.Write("Enter a tracking code to search: ");
    //string searchCode = Console.ReadLine() ?? "";

    //Shipment? foundShipment = center02[searchCode];

    //if (foundShipment != null)
    //    Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
    //else
    //    Console.WriteLine("Shipment not found.");



    //Console.Write("Enter a tracking code to Remove the shipment: ");
    //string RemoveCode = Console.ReadLine() ?? "";

    //Shipment? RemoveShipment = center02[searchCode];

    //if (foundShipment == null)
    //    Console.WriteLine("Shipment not found.");
    //else
    //    Console.WriteLine($"Shipment removed Successfully");


#endregion
    #region Assignment-oop02
    DeliveryAddress addr = new DeliveryAddress("Alex", "Soyouf", 16);
StandardShipment s1 = new StandardShipment("SH-201", "Books", 2, 30, addr);
s1.PrintShipment();   


DeliveryAddress addr1 = new DeliveryAddress("Alexandria", "Louran", 20);
StandardShipment std1 = new StandardShipment("SH-401", "Clothes", 2, 40, addr1);


DeliveryAddress addr2 = new DeliveryAddress("Giza", "6th of october", 120);
ExpressShipment exp1 = new ExpressShipment("SH-402", "Electronics", 5, 50, addr2, 15);


DeliveryAddress addr3 = new DeliveryAddress("Cairo", "NewCairo", 37);
InternationalShipment intl1 = new InternationalShipment("SH-403", "Machinery", 20, 100, addr3, "Germany", 30);

Shipment[] allShipments = { std1, exp1, intl1 };

Console.WriteLine("--- Demonstrating Inheritance ---");
foreach (Shipment s in allShipments)
{
    s.PrintShipment();                          // inherited method, works for all
    Console.WriteLine($"Type: {s.GetType().Name}");  
    separator();
}

center02.PrintAllShipments();

#endregion

