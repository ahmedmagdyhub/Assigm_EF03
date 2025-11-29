using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    [Owned ]
    internal class Phones
    {
        public  string  phone { get; set; }
        [ForeignKey(nameof(Airline))]
        public int AirlineId { get; set; }
        [InverseProperty(nameof(Airline.Phoness))]
        public Airline Airlines { get; set; } = null!;
    }
}
