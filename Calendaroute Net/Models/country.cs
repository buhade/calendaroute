using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calendaroute_Net.Models
{
    public class Country
    {
        public int Id { get; set; }

        public string Iso { get; set; }

        public string Name { get; set; }

        public string Nicename { get; set; }

        public string Iso3 { get; set; }  // NULL olabilir

        public int? Numcode { get; set; } // Nullable int (çünkü DEFAULT NULL)

        public int Phonecode { get; set; } // NOT NULL
    }
}