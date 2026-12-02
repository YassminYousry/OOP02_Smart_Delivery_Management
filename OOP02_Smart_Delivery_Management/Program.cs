using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace OOP02_Smart_Delivery_Management
{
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
        }
    }
}
