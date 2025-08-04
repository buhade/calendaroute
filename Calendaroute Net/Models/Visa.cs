using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calendaroute_Net.Models
{
    public class VisaInfo
    {
        public string passport_of { get; set; }
        public string passport_code { get; set; }
        public string destination { get; set; }
        public string cid { get; set; }
        public string continent { get; set; }
        public string capital { get; set; }
        public string currency { get; set; }
        public string pass_valid { get; set; }
        public string phone_code { get; set; }
        public string timezone { get; set; }
        public string except_text { get; set; }
        public string visa { get; set; }
        public string color { get; set; }
        public string stay_of { get; set; }
        public string link { get; set; }
        public string embassy { get; set; }
        public bool error { get; set; }
    }
}