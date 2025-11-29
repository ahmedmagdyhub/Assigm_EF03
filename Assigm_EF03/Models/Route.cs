using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{

    internal class Route
    {
        [Key]
        public int Id { get; set; }

        public string Distance { get; set; }

        public string Distination { get; set; }

        public string Origin { get; set; }

        public string Classification { get; set; }
        [InverseProperty (nameof (AircraftRoute.Route))]
        public ICollection<AircraftRoute> Routeaircraft { get; set; } = new HashSet<AircraftRoute>();

    }
}
