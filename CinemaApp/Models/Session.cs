using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CinemaApp.Models
{
    public class Session
    {
        public int SessionID { get; set; }
        public int MovieID { get; set; }
        public string MovieTitle { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public string Hall { get; set; }
        public decimal Price { get; set; }

        public DateTime FullDateTime
        {
            get { return SessionDate.Date + SessionTime; }
        }
    }
}
