
namespace Smart_Delivery_Managment_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Create Delivery Center (1 & 2)
            string centerName;

            do
            {
                Console.Write("Enter Delivery Center Name: ");
                centerName = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(centerName))
                    Console.WriteLine("Center name cannot be empty.");

            }
            while (string.IsNullOrWhiteSpace(centerName));

            DeliveryCenter center = new DeliveryCenter(centerName);

            #endregion

            #region Create one StandardShipment (3)

            Console.WriteLine($"\nEnter Standard Shipment Data");

            // trackingCode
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

            // description
            string description;
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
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

            // deliveryFee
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

            // address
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

                StandardShipment shipment =
                    new StandardShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Standard Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Create one ExpressShipment (4)

            Console.WriteLine($"\nEnter Express Shipment Data");

            // Reusing variables for ExpressShipment
            // trackingCode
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

            // description
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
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

            // deliveryFee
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

            // city
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(city))
                    Console.WriteLine("City cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(city));

            // street
            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(street))
                    Console.WriteLine("Street cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(street));

            // buildingNumber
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

            // extraFee
            decimal extraFee;

            while (true)
            {
                Console.Write("Extra Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out extraFee))
                {
                    Console.WriteLine("Invalid extra fee.");
                    continue;
                }

                if (extraFee < 0)
                {
                    Console.WriteLine("Extra fee cannot be negative.");
                    continue;
                }

                break;
            }

            // Create DeliveryAddress and ExpressShipment objects and add to center
            try
            {
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                ExpressShipment shipment =
                    new ExpressShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address,
                        extraFee);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Express Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Create one InternationalShipment (5)

            Console.WriteLine($"\nEnter International Shipment Data");

            // trackingCode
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

            // description
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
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

            // deliveryFee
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

            // address
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(city))
                    Console.WriteLine("City cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(city));

            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(street))
                    Console.WriteLine("Street cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(street));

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

            // destinationCountry
            string destinationCountry;

            do
            {
                Console.Write("Destination Country: ");
                destinationCountry = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(destinationCountry))
                    Console.WriteLine("Destination Country cannot be empty.");

            }
            while (string.IsNullOrWhiteSpace(destinationCountry));

            // customsFee
            decimal customsFee;

            while (true)
            {
                Console.Write("Customs Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out customsFee))
                {
                    Console.WriteLine("Invalid customs fee.");
                    continue;
                }

                if (customsFee < 0)
                {
                    Console.WriteLine("Customs fee cannot be negative.");
                    continue;
                }

                break;
            }

            try
            {
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                InternationalShipment shipment =
                    new InternationalShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address,
                        destinationCountry,
                        customsFee);

                if (center.AddShipment(shipment))
                    Console.WriteLine("International Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Print All Shipments (8)
            Console.WriteLine("\n======================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("======================================");

            center.PrintAllShipments();
            #endregion

            #region Search for a shipment using the existing tracking code indexer (9)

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

            #region Remove one shipment using its tracking code (10)

            Console.Write("\nEnter Tracking Code To Remove: ");
            string removeCode = Console.ReadLine()!;

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            #endregion

            #region Print the Remaining Shipments (11)

            Console.WriteLine("\n======================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("======================================");

            center.PrintAllShipments();

            #endregion

        }
    }
}
