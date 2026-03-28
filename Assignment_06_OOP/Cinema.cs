using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06_OOP
{
    internal partial class Cinema
    {
        private Ticket[] tickets = new Ticket[10];
        private int Count = 0;
        public void AddTicket(Ticket ticket)
        {
            tickets[Count++] = ticket;
        }
        public Ticket[] GetTickets()
        {
            return tickets;
        }
    }
}
