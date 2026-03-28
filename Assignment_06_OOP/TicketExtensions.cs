using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal static class TicketExtensions
    {
        public static string GetReceipt(this Ticket t)
        {
            StringBuilder s = new StringBuilder();

            s.AppendLine("========== Receipt ==========");
            s.AppendLine("Movie   : "+ t.MovieName);
            s.AppendLine("Type    : "+ t.GetType().Name);
            s.AppendLine("Price   : "+ t.Price);
            s.AppendLine("Final   : "+ t.CalculateFinalPrice().ToString("0.00"));
            s.AppendLine("Status  : "+ (t.IsBooked ? "Booked" : "Not Booked"));
            s.AppendLine("=============================");
            return s.ToString();
        }
        public static double TotalRevenue(this Ticket[] tickets)
        {
            double total = 0;
            foreach (var t in tickets)
            {
                if (t != null && t.IsBooked)
                {
                    total += t.CalculateFinalPrice();
                }
            }
            return total;
        }
    }
}
