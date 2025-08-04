using Calendaroute_Net.eXTERNAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calendaroute_Net.Models
{
    public class FlightApiResponse
    {
        public List<FlightData> Data { get; set; }
        public bool Status { get; set; }
        public string Message { get; set; }
    }
    public class FlightData
    {
        public string DepartureDate { get; set; }
        public string ReturnDate { get; set; }
        public bool IsCheapest { get; set; }
        public Price PriceRounded { get; set; }
    }

    public class Price
    {
        public string CurrencyCode { get; set; }
        public int Units { get; set; }
        public int Nanos { get; set; }
    }
}