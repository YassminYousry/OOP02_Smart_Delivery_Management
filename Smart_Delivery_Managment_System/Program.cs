
namespace Smart_Delivery_Managment_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 02

            #region Create Delivery Center (A)

            DeliveryCenter center = new DeliveryCenter();

            #endregion

            #region Read 3 Shipments And Add Them (B & C)
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                string trackingCode;

                while (true)
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(trackingCode))
                    {
                        Console.WriteLine("Tracking code cannot be empty.");
                        continue;
                    }

                    if (center.ContainsTrackingCode(trackingCode))
                    {
                        Console.WriteLine("Tracking code already exists.");
                        continue;
                    }

                    break;
                }

                string description;
                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(description))
                        Console.WriteLine("Description cannot be empty.");
                }
                while (string.IsNullOrWhiteSpace(description));

                decimal weight;
                while (true)
                {
                    Console.Write("Weight: ");

                    if (!decimal.TryParse(Console.ReadLine(), out weight))
                    {
                        Console.WriteLine("Invalid weight.");
                        continue;
                    }

                    if (weight <= 0)
                    {
                        Console.WriteLine("Weight must be greater than 0.");
                        continue;
                    }

                    break;
                }

                decimal deliveryFee;
                while (true)
                {
                    Console.Write("Delivery Fee: ");

                    if (!decimal.TryParse(Console.ReadLine(), out deliveryFee))
                    {
                        Console.WriteLine("Invalid delivery fee.");
                        continue;
                    }

                    if (deliveryFee <= 0)
                    {
                        Console.WriteLine("Delivery fee must be greater than 0.");
                        continue;
                    }

                    break;
                }

                string city;
                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(city))
                        Console.WriteLine("City cannot be empty.");
                }
                while (string.IsNullOrWhiteSpace(city));

                string street;
                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(street))
                        Console.WriteLine("Street cannot be empty.");
                }
                while (string.IsNullOrWhiteSpace(street));

                int buildingNumber;
                while (true)
                {
                    Console.Write("Building Number: ");

                    if (!int.TryParse(Console.ReadLine(), out buildingNumber))
                    {
                        Console.WriteLine("Invalid building number.");
                        continue;
                    }

                    if (buildingNumber <= 0)
                    {
                        Console.WriteLine("Building number must be greater than 0.");
                        continue;
                    }

                    break;
                }

                try
                {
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
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    i--;
                }
            }
            #endregion

            #region Print All Shipments Using Integer Indexer (D)

            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipment();
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"Shipment {i + 1} does not exist.");
                }
            }

            #endregion

            #region Search Using Tracking Code (E & F & G)

            Shipment foundShipment;

            while (true)
            {
                Console.Write("\nEnter a tracking code to search: ");
                string searchCode = Console.ReadLine()!;

                foundShipment = center[searchCode];

                if (foundShipment != null)
                    break;

                Console.WriteLine("Shipment not found. Please try again.");
            }

            Console.WriteLine(
                $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");

            #endregion

            #endregion
        }
    }
}
