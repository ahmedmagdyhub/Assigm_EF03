using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    internal class Airline
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Cont_Person { get; set; }
        [InverseProperty (nameof (Phones.Airlines))]
        public ICollection<Phones> Phoness { get; set; } = new HashSet<Phones>();
        [InverseProperty(nameof (AirCraft.Airlines))]
        public ICollection<AirCraft> Aircrafts { get; set; } = new HashSet<AirCraft>();
        [InverseProperty(nameof (Employee .Airlines))]
        public ICollection<Employee> Employees  { get; set; } = new HashSet<Employee>();
        [InverseProperty (nameof (Transaction.Airlines))]
        public ICollection<Transaction> Transactions  { get; set; } = new HashSet<Transaction>();


    }
}
