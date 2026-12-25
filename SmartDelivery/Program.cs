namespace SmartDelivery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            // first use of Shipment, so the static constructor runs here (no object created)
            Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir St", 10));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Cairo", "Haram St", 25), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120,
                new DeliveryAddress("Berlin", "Main St", 5), "Germany", 100);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            ShowCopying(standard);

            standard.TrackingStatus = "In Transit";
            express.TrackingStatus = "Out For Delivery";
            international.TrackingStatus = "Delivered";

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            standard.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            standard.UpdateTrackingStatus("Delivered");

            ShowPreviousFeatures(standard, express, international);

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }

        static void ShowCopying(Shipment original)
        {
            DeliveryUtilities.PrintSystemTitle("Object Copying");

            // only the reference is copied
            Shipment assigned = original;
            Console.WriteLine($"Original Shipment : {original.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(original, assigned)}");

            // CopyShipment creates a new object
            Shipment copy = original.CopyShipment();
            Console.WriteLine($"Same Object After CopyShipment : {ReferenceEquals(original, copy)}");

            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            Shipment shallow = original.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(original, shallow)}");
            ChangeCopyAddress(original, shallow);

            original.Destination.City = "Cairo"; // reset before the deep copy

            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            Shipment deep = original.DeepCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(original, deep)}");
            ChangeCopyAddress(original, deep);
        }

        static void ChangeCopyAddress(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");

            copy.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(original.Destination, copy.Destination)}");
        }

        static void ShowPreviousFeatures(StandardShipment standard, ExpressShipment express, InternationalShipment international)
        {
            DeliveryUtilities.PrintSystemTitle("Previous Features");

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();

            Shipment[] shipments = { standard, express, international };
            ITrackable[] trackables = { standard, express, international };
            IInsurable[] insurables = { standard, express, international };

            Console.WriteLine("Printing Using DeliveryHelper...");
            foreach (Shipment shipment in shipments)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine();
            }

            DeliveryUtilities.PrintSystemTitle("Printing Using Shipment[]...");
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            DeliveryUtilities.PrintSystemTitle("Center Tracking Statuses");
            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSystemTitle("ITrackable[]");
            foreach (ITrackable item in trackables)
                DeliveryReport.PrintShipment(item);

            DeliveryUtilities.PrintSystemTitle("IInsurable[]");
            foreach (IInsurable item in insurables)
                DeliveryReport.PrintInsurance(item);

            DeliveryUtilities.PrintSystemTitle("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            DeliveryUtilities.PrintSystemTitle("Sealed Class and Sealed Method");
            CompletedShipment completed = new CompletedShipment("SH004", "Books", 1, 40,
                new DeliveryAddress("Mansoura", "Gomhoria St", 7));
            completed.PrintShipment();
            // nothing can inherit from CompletedShipment because it is sealed

            InternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 2, 100,
                new DeliveryAddress("Paris", "Central St", 3), "France", 80);
            priority.GenerateCustomsReport();
            // a child of PriorityInternationalShipment can't override GenerateCustomsReport

            DeliveryUtilities.PrintSystemTitle("Search and Remove");
            Shipment found = center["SH002"];
            if (found != null)
                found.PrintShipment();

            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            Console.WriteLine("Remaining Shipments");
            center.PrintAllShipments();
        }
    }
}
