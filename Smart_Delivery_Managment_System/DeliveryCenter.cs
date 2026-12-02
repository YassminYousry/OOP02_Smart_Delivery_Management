using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    public class DeliveryCenter
    {
        #region Fields
        private Shipment[] shipments;
        private int count;
        private string centerName;

        #endregion

        #region Properties
        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Center name cannot be null, empty, or whitespace.");

                centerName = value;
            }
        }
        #endregion

        #region Constructors
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            count = 0;
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }
        #endregion

        #region Indexers
        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return default;
            }

            set
            {
                if (index >= 0 && index < count)
                    shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment shipment)
        {
            if (count >= 20)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }

        public bool ContainsTrackingCode(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode.Equals(
                    trackingCode,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode.Equals(
                        trackingCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null!;
                    count--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            if (count == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }

        #endregion
    }
}
