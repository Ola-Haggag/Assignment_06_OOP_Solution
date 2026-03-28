using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal class VIPTicket : Ticket
    {
        public bool HasLounge { get; set; }
        public double Fee { get; set; }

        public VIPTicket(string movieName, double price, bool lounge, double fee): base(movieName, price)
        {
            HasLounge = lounge;
            Fee = fee;
        }
        public override double CalculateFinalPrice()
        {
            return (Price + Fee) * 1.14;
        }
    }
}
