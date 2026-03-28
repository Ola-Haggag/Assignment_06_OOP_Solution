using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal class StandardTicket : Ticket
    {
        public string Seat { get; set; }
        public StandardTicket(string movieName, double price, string seat): base(movieName , price)
        {
            Seat = seat;
        }
        public override double CalculateFinalPrice()
        {
            return Price * 1.14;
        }
    }
}
