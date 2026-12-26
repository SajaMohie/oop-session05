namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            /*Q1.Object Copying
            a) What happens when you assign one object variable to another object variable?
            ##they will share the same reference, both point to the same object in memory. ##

            b) Does assigning one object to another create a new object? Explain.
            ##NO, It only copies the reference##

            c) What is the difference between copying an object and copying its reference?
            ##
                Copying Object : Creates a new object - Each object has its own data - Edit doen't affect the other
                Copying Reference : Copies the reference - point to the same object - Edit affects the other
            ##


            Q2.Shallow Copy vs Deep Copy
            a) What is a Shallow Copy?
            ##
            Shallow Copy creates a new object and copies the values of the original object's fields, 
            reference-type fields are copied as references, not as separate objects.
            ##

            b) What is a Deep Copy?
            ## Deep Copy creates a new object and also creates independent copies of its referenced objects.##

            c) What happens to reference-type members when a Shallow Copy is created?
            ##point to the same objects as the original object's reference-type members.##

            d) What happens to reference-type members when a Deep Copy is created?
            ##
            New independent objects are created for reference-type members, 
            so changes in the copied object do not affect the original object.
            ##

            e) Give one situation where Deep Copy would be safer than Shallow Copy.
            ##copying a shipment's delivery information before modifying its destination.##


            Q3.Static Members
            a) What is a static field, and how is it different from an instance field?
            ##
            Static Field: belongs to the class itself and is shared among all objects.
            Instance Field: belongs to each individual object.
            ##

            b) What is a static method? Can a static method directly access instance members?
            ##
            A Static Method belongs to the class and can be called 
            without creating an object and can not directly access instance members.
            ##

            c) What is a static constructor, and when is it executed?
            ##
             Static Constructor initializes static members of a class.
             It has the same name as the class, no access modifier, no parameters
             runs automatically only once and cannot be called manually.
            ##

            d) What is a static class? Can you create an object from a static class?
            ##
            static class is a class that belongs to the type itself rather than to 
            individual instances, and no, you can't create an object from it 
            (for example, using new). Instead, you access its methods, fields, 
            or properties directly through the class name.
            ##


            Q4.Extension Methods
            a) What is an Extension Method?
            ##
            Extension Method allows us to add new methods to an existing type 
            without modifying its original source code or inheriting from it.
            ##

            b) What keyword must be used in the first parameter of an extension method?
            ##this keyword##

            c) Where must an extension method be declared?
            ##It must be declared inside a non-nested static class.##

            d) Can an extension method access private members of the class it extends?
            ##No it cant##



            Q5.Partial Classes and Partial Methods
            a) What is a Partial Class?
            ##
            A Partial Class allows us to split one class definition into 
            multiple files using the partial keyword.
            ##

            b) Why would a developer split one class into multiple files?
            ##organize large classes, improve readability, and separate responsibilities##

            c) What is a Partial Method?
            ##
            declared in one part of a partial class and implemented 
            in another part of the same class
            ##

            d) What happens if a declared partial method has no implementation?
            ##
            For the traditional private void partial method form used in this assignment, 
            if it has no implementation, its declaration and calls are removed 
            by the compiler.
            ##
             */
            #endregion

            #region ThreeShipments
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                new DeliveryAddress("Cairo", "Street 1", 10));


            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                default,
                30);


            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                default,
                "Germany",
                100);


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            //StaticMethod
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());

            #endregion

            #region Practical

            //ObjectCopy
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;


            Console.WriteLine("Original Shipment : " + shipment1.TrackingCode);
            Console.WriteLine("Assigned Shipment : " + shipment2.TrackingCode);


            Console.WriteLine("\nSame Object : " + ReferenceEquals(shipment1, shipment2));
            Console.WriteLine();

            //ShallowCopy

            Shipment shallowOne = standard;

            Shipment shallowTwo = shallowOne.ShallowCopy();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------\n");

            Console.WriteLine("Original Shipment Address : " + shallowOne.Destination.city);
            Console.WriteLine("Copied Shipment Address   : " + shallowTwo.Destination.city);

            Console.WriteLine("\nChanging copied shipment address...");

            shallowTwo.Destination.city = "Giza";

            Console.WriteLine("\nOriginal Shipment Address : " + shallowOne.Destination.city);
            Console.WriteLine("Copied Shipment Address   : " + shallowTwo.Destination.city);

            Console.WriteLine("\nSame DeliveryAddress Object : " +
                ReferenceEquals(shallowOne.Destination, shallowTwo.Destination));
            Console.WriteLine();

            // After Shallow Copy demonstration

            standard.Destination.city = "Cairo";


            //DeepCopy

            Shipment deepOne = standard;

            Shipment deepTwo = deepOne.DeepCopy();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------\n");

            Console.WriteLine("Original Shipment Address : " + deepOne.Destination.city);
            Console.WriteLine("Copied Shipment Address   : " + deepTwo.Destination.city);

            Console.WriteLine("\nChanging copied shipment address...");

            deepTwo.Destination.city = "Giza";

            Console.WriteLine("\nOriginal Shipment Address : " + deepOne.Destination.city);
            Console.WriteLine("Copied Shipment Address   : " + deepTwo.Destination.city);

            Console.WriteLine("\nSame DeliveryAddress Object : " +
                ReferenceEquals(deepOne.Destination, deepTwo.Destination));


            //StaticField
            //Console.WriteLine("\nTotal Shipments Created : " + Shipment.TotalShipmentsCreated);
            //StaticMethod
            //Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());

            //StaticClass


            //ExtentionMethod
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine();

            Console.WriteLine("SH001 Is Delivered : " + standard.IsDelivered());

            Console.WriteLine("SH003 Is Delivered : " + international.IsDelivered());


            //PartialMethod

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            standard.UpdateTrackingStatus("Out For Delivery");

            //StaticUtilities

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            international.UpdateTrackingStatus("Delivered");

            #endregion




        }


    }
}
