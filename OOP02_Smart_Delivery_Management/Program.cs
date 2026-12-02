using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace OOP02_Smart_Delivery_Management
{
    #region Q02
    public class Shipment
    {
        public string TrackingCode { get; set; }
    }

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01_a
            // A class is a reference type, so variables store a reference to the same object. A struct is a value type, so variables contain their own copy of the data. Classes support inheritance and can be null, while structs do not support inheritance and cannot be null unless declared as nullable.

            ///Use a Struct when:
            ///The object is small.
            ///It mainly stores data.
            ///You want copy - by - value behavior.
            ///Examples: Point, DateTime, DeliveryAddress.

            ///Use a Class when:
            ///The object is large or complex.
            ///Multiple variables should refer to the same object.
            ///You need inheritance and polymorphism.
            ///Examples: Customer, Shipment, Order.
            #endregion

            #region Q01_b
            // Classes are more suitable for large applications because they support inheritance, polymorphism, and efficient reference-based memory management. They are better for modeling complex objects and make large systems easier to maintain, extend, and reuse.
            #endregion

            #region Q02

            #region _a
            // The parent class is Shipment
            #endregion

            #region _b
            // The child class is ExpressShipment
            #endregion

            #region _c
            // public string TrackingCode { get; set; }
            #endregion

            #region _d
            // Inheritance is better because it allows common code to be written once in a base class and reused by multiple derived classes. This reduces code duplication, makes the program easier to maintain, and helps prevent errors. If a change is needed, it can be made in one place instead of updating multiple classes.
            #endregion

            #endregion

        }
    }
}
