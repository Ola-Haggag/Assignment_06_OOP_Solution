using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        public IMAXTicket(string movieName, double price, bool is3D): base(movieName, price)
        {
            Is3D = is3D;
        }
        public override double CalculateFinalPrice()
        {
            double final = Price * 1.14;
            if(Is3D)
            {
                final = final + 10;
            }
            return final;
        }
    }
}
