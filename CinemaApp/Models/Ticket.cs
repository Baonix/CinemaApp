using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaApp.Models
{
    public class Ticket
    {
        public int TicketID { get; set; }
        public int SessionID { get; set; }
        public string MovieTitle { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public string Hall { get; set; }
        public decimal Price { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
