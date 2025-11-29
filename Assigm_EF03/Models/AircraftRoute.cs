using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    [PrimaryKey(nameof(AircraftId), nameof(RouteId))]

    internal class AircraftRoute
    {
        [ForeignKey(nameof(AirCraft))]
        public  int AircraftId { get; set; }

        [InverseProperty(nameof (AirCraft .Aircraftroute ))]
        public AirCraft AirCraft { get; set; } = null!;
        [ForeignKey(nameof(Route))]

        public int RouteId { get; set; }
        [InverseProperty(nameof(Route.Routeaircraft ))]

        public Route Route { get; set; } = null!;
        public int Num_of_Passenger { get; set; }
        public  decimal  Price { get; set; }
        public  DateTime Departure { get; set; }
        public DateTime  Arrival { get; set; }

        public int Duration { get; set; }
    }
}
