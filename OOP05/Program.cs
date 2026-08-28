namespace OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1 : Object Copying

            //// a)
            //Console.WriteLine("Both variables refer to the same object in memory.");

            //// b)
            //Console.WriteLine(" No it only copies the reference, not the object.");

            //// c)
            //Console.WriteLine("Copying the object’s reference means both variables point to the same object. Copying the object creates a new separate object.");

            #endregion

            #region Q2 : Shallow vs Deep Copy

            //// a)
            //Console.WriteLine("A Shallow Copy copies the object, but reference-type members still point to the same objects.");

            //// b)
            //Console.WriteLine("A Deep Copy creates a new object and also copies its referenced objects.");

            //// c)
            //Console.WriteLine("Reference-type members point to the same objects.");

            //// d)
            //Console.WriteLine("Reference-type members point to new separate objects.");

            //// e)
            //Console.WriteLine("When you need to modify the copied object without affecting the original object.");

            #endregion

            #region Q3 : Static Members

            //// a)
            //Console.WriteLine("static field belongs to the class and is shared by all objects. An instance field belongs to each object separately.");

            //// b)
            //Console.WriteLine("static method belongs to the class. It cannot directly access instance members.\r\n");

            //// c)
            //Console.WriteLine("A static constructor initializes static members. It runs automatically once, before the class is first used.");

            //// d)
            //Console.WriteLine("static class contains only static members. You cannot create an object from a static class.\r\n");
            #endregion

            #region Q4 : Extension Method
            //// a) 
            //Console.WriteLine(" An extension method adds a new method to an existing type without changing its original code.");

            //// b)
            //Console.WriteLine("The first parameter must use the this keyword.");

            //// c)
            //Console.WriteLine("It must be declared inside a static class.");

            //// d)
            //Console.WriteLine("No, it cant directly access private members.");

            #endregion

            #region Q5 : Partial Classes & Methods

            //// a) 
            //Console.WriteLine("partial class allows one class to be divided into multiple files");

            //// b)
            //Console.WriteLine("To organize large code and make it easier to manage.");

            //// c)
            //Console.WriteLine(" partial method is a method whose declaration and implementation can be written in different parts of a partial class.");

            //// d)
            //Console.WriteLine("If it has no implementation, it is removed by the compiler, for partial methods that allow no implementation.");

            #endregion

            #region Part02 : Smart Delivery Management System

           // DeliveryUtilities.PrintSeparator();
           //Console.WriteLine("Smart DeliveryManagement System");
           // DeliveryUtilities.PrintSeparator();

           // // a) Object Copy

           // Shipment sh1 = new Shipment("SHOO1", "lap", 3.0, 2.0m, new DeliveryAddress("cairo", "hanbal", 12));
           // Shipment sh2 = sh1;

           // Console.WriteLine("\nShipment System Initialized\n");
           // DeliveryUtilities.PrintSeparator();

           // sh2.TrackingCode = "SH002";
           // Console.WriteLine("\nObject Copying\n");
           // DeliveryUtilities.PrintSeparator();

           // Console.WriteLine("\nOriginal Shipment : " + sh1.TrackingCode);
           // Console.WriteLine("Assigned Shipment : " + sh2.TrackingCode);

           // Console.Write("\nSame Object : "  );
           // Console.WriteLine(sh1 == sh2);

           // // b) Shallow Copy

           // Console.WriteLine("\n----------------------------------------------------");
           // Console.WriteLine("Shallow Copy");
           // Console.WriteLine("----------------------------------------------------");

           // Shipment shallow = sh1;
           // Console.WriteLine("\nOriginal Shipment Address : " + sh1.Destination.City);
           // Console.WriteLine("Copied Shipment Address : " + shallow.Destination.City);

           // Console.WriteLine("\nChanging Copied shipment address...");

           // shallow = sh1.ShallowCopy();
           // shallow.Destination.City = "Giza";

           // Console.WriteLine("\nOriginal Shipment Address : " + sh1.Destination.City);
           // Console.WriteLine("Copied Shipment Address : " + shallow.Destination.City);

           // Console.Write("\nSame DeliveryAddress Object : ");
           // Console.WriteLine(sh1.Destination.City == shallow.Destination.City);

           // // c) Deep Copy

           // Console.WriteLine("\n----------------------------------------------------");
           // Console.WriteLine("Deep Copy");
           // Console.WriteLine("----------------------------------------------------\n");

           // Shipment deep = sh1;
           // Console.WriteLine("\nOriginal Shipment Address : " + sh1.Destination.City);
           // Console.WriteLine("Copied Shipment Address : " + deep.Destination.City);

           // Console.WriteLine("\nChanging Copied shipment address...");

           // deep = sh1.DeepCopy();

           // deep.Destination.City = "madinaty";
           // Console.WriteLine("\nOriginal Shipment Address : " + sh1.Destination.City);
           // Console.WriteLine("Copied Shipment Address : " + deep.Destination.City);

           // Console.Write("\nSame DeliveryAddress Object : ");
           // Console.WriteLine(sh1.Destination.City == deep.Destination.City);
           // Console.WriteLine();

           // // c) Static Counter

           // Shipment.TotalShipmentsCreated = 0;
           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine("Creating Shipments");
           // DeliveryUtilities.PrintSeparator();

           // Shipment st1 = new StandardShipment("SH001", "lap", 3.0, 2.5m, new DeliveryAddress("Cairo", "Hanbal", 11));
           // Console.WriteLine("\nStandard Shipment Created");

           // Shipment ex2 = new ExpressShipment("SH002", "Phone", 2.0, 1.5m, new DeliveryAddress("Cairo", "Hanbal", 11), 4.0m);
           // Console.WriteLine("Express Shipment Created");
            
           // Shipment int3 = new InternationalShipment("Cairo", 2.3m, "SH001", "lap", 3.0, 2.5m, new DeliveryAddress("Cairo", "Hanbal", 11));
           // Console.WriteLine("International Shipment Created");

           // Console.WriteLine("\nTotal Shipment Created: " + Shipment.GetTotalShipmentsCreated()+"\n");

           // // d) DeliveryUtilities

           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine("Static Utilities");
           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine();
           // DeliveryUtilities.PrintSeparator() ;
           // DeliveryUtilities.PrintSystemTitle();
           // DeliveryUtilities.PrintSeparator();

           // // e) Extention Methods

           // Console.WriteLine();
           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine("Extention Methods");
           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine();

           // Console.WriteLine(ShipmentExtentions.GetSummary(st1));
           // Console.WriteLine(ShipmentExtentions.GetSummary(ex2));
           // Console.WriteLine(ShipmentExtentions.GetSummary(int3));


           // Console.WriteLine("SH001 is Delivered : "+ShipmentExtentions.IsDelivered(st1)); 
           // Console.WriteLine("SH003 Is Delivered : "+ShipmentExtentions.IsDelivered(int3)+"\n");

           // // f) Partial Methods

           // DeliveryUtilities.PrintSeparator();
           // Console.WriteLine("Partial Method");
           // DeliveryUtilities.PrintSeparator();

           // Console.WriteLine();
           // st1.UpdateTrackingStatus("Pending\n");
           // DeliveryUtilities.PrintSeparator();

            #endregion
        }
    }
}

