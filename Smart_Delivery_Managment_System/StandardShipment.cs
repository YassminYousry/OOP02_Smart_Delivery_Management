using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class StandardShipment : Shipment
    {
        #region Constructors
        public StandardShipment(string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion

    }

}

