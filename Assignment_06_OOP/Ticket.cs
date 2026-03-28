using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal abstract class Ticket
    {
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        public Ticket(string movieName, double price)
        {
            MovieName = movieName;
            Price = price;
        }
        public abstract double CalculateFinalPrice();
        public virtual void Book()
        {
            IsBooked = true;
        }
        public virtual void Cancel()
        {
            IsBooked = false;
        }
        public override string ToString()
        {
            return "MovieName:  " + MovieName + " | Price: " + Price 
                + " | Final:" + CalculateFinalPrice().ToString("0.00") + " | Booked: " + IsBooked;
        }
    }
}
