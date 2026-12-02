using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    public struct DeliveryAddress
    {
        #region Fields
        private string city;
        private string street;
        private int buildingNumber;
        #endregion

        #region Properities
        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    city = value;
            }
        }

        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    street = value;
            }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                if (value > 0)
                    buildingNumber = value;
            }
        }
        #endregion

        #region Constructors
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = "Unknown";
            this.street = "Unknown";
            this.buildingNumber = 1;

            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        #endregion

        #region Methods
        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
        #endregion
    }
}
