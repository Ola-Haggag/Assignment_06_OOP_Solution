using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets ---");
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] != null)
                {
                    var t = tickets[i];
                    Console.WriteLine("[Ticket # " +(i + 1) + "]" +t.MovieName +" | Final : " 
                        + t.CalculateFinalPrice().ToString("0.00") + " | Booked: " + t.IsBooked);
                }
            }
        }
    }
}
