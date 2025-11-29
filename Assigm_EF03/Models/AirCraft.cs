using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    internal class AirCraft
    {

        [Key]
        public int Id { get; set; }
        public int Capacity { get; set; }

        public string  Model { get; set; }
        [InverseProperty (nameof (AircraftRoute.AirCraft ))]
        public ICollection<AircraftRoute > Aircraftroute { get; set; } = new HashSet<AircraftRoute>();
        [ForeignKey(nameof (Airline))]
        public int AirlineID { get; set; }
        [InverseProperty(nameof (Airline.Aircrafts))]
        public Airline Airlines { get; set; } = null!;

        public Crew Crews { get; set; } = null!;


    }
}
