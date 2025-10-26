using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salalah_Delivery_Express
{
    public class Delivery
    {
        public Delivery ID { get; set; }
        public Customer Customer { get; set; }
        public Driver Driver { get; set; }
        public string Status { get; set; }

        public Delivery(Delivery ID ,Customer Customer, Driver Driver)

        {
            Customer = Customer;
            Driver = Driver;
            Status = "Pending";

            Driver.Deliveries.Add(this);
        }
        public void ChangeStatus(string newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"  #{DeliveryID} : {newStatus}");
        }

    }
}

