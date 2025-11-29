using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    internal class Crew
    {
        public  int AircraftId { get; set; }
        public string Maj_pillot { get; set; }

        public string Assis_pillot { get; set; }
        public string Host_1 { get; set; }
        public string Host_2 { get; set; }

        public AirCraft AirCrafts { get; set; } = null!;

    }
}
