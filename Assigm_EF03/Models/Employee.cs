using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    internal class Employee
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public char Gender { get; set; }
        [Required]
        public string Position { get; set; }
        [Range(1990, 2005)]
        public int BD_Year { get; set; }
        [Range(1, 12)]
        public int BD_Month { get; set; }
        [Range(1, 30)]
        public int BD_Day { get; set; }
        [InverseProperty(nameof(Qulifactions.Employees))]
        public ICollection<Qulifactions> Qulifactionss { get; set; } = new HashSet<Qulifactions>();


        [ForeignKey(nameof(Airlines))]
        public  int AirlineID { get; set; }
        [InverseProperty(nameof(Airline.Employees))]
        public Airline Airlines { get; set; } = null!;
    }
}
