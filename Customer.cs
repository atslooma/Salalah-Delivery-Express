using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salalah_Delivery_Express
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }

        public Customer(int id, string name, string address)
        {
            Id = id;
            Name = name;
            Address = address;
        
        }


    }
}