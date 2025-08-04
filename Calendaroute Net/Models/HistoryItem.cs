using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calendaroute_Net.Models
{
    public class HistoryItem
    {
        public string Type { get; set; }

        // Common for flights
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public string DepartureDate { get; set; }
        public string ReturnDate { get; set; }
        public string Price { get; set; }

        // For visa
        public string Passport { get; set; }
        public string Destination { get; set; }
        public string Result { get; set; }
    }    
}