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
        #endregion

        #region Constructors
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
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
            if (count >= 10)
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

        #endregion
    }
}
