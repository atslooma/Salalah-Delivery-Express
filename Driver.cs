using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salalah_Delivery_Express
{
    public class Driver
    {
        public int DriverId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string VehicleNumber { get; set; }
        public List<Delivery> Deliveries { get; set; }
        public Driver(int DriverID, string name, string phone, string vehicleNumber)
        {
            DriverId = DriverID;
            Name = name;
            Phone = phone;
            VehicleNumber = vehicleNumber;

        }
    }
}