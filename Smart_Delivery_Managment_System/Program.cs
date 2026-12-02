
namespace Smart_Delivery_Managment_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            //DeliveryAddress address1 = new DeliveryAddress("Mansoura", "El Gomhoria St.", 10); //original

            //DeliveryAddress address2 = address1; //copy

            //address2.City = "Cairo";
            //address2.BuildingNumber = 20;
            //address2.Street = "Dokki St.";

            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress()); //10 El Gomhoria St., Mansoura

            //Console.WriteLine();

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress()); // 20 Dokki St., Cairo
            #endregion

            #region Part 02

            #region Create Delivery Center (A)

            DeliveryCenter center = new DeliveryCenter();

            #endregion

            #region Read 3 Shipments And Add Them (B & C)

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine()!;

                Console.Write("Description: ");
                string description = Console.ReadLine()!;

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment =
                    new Shipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            #endregion

            #region Print All Shipments Using Integer Indexer (D)

            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            #endregion

            #region Search Using Tracking Code (E & F & G)

            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine()!;

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion

            #region Demonstrate Struct Copy Behavior

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir St.", 15);

            DeliveryAddress copied = original;

            copied.City = "Mansoura";
            copied.Street = "El Gomhoria St.";
            copied.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");

            Console.WriteLine($"Copied Address: {copied.GetFullAddress()}");

            #endregion

            #endregion
        }
    }
}
