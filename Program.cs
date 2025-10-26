using System.Numerics;
using System.Xml.Linq;

namespace Salalah_Delivery_Express
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"--- معلومات السائق ---");
            Console.WriteLine($"الرقم: {DriverId}");
            Console.WriteLine($"الاسم: {Name}");
            Console.WriteLine($"الهاتف: {Phone}");
            Console.WriteLine($"رقم السيارة: {VehicleNumber}");
        }
    }
}
