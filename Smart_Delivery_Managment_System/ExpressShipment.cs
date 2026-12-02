using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class ExpressShipment : Shipment
    {
        #region Fields
        private decimal extraFee;
        #endregion

        #region Properities
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(ExtraFee),
                        "Extra fee cannot be negative.");

                extraFee = value;
            }
        }
        #endregion

        #region Constructors
        public ExpressShipment(string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        #endregion

        #region Methods
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        #endregion



    }
}
