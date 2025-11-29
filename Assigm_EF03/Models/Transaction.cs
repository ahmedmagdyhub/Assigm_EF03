using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int amount { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [ForeignKey(nameof (Airline))]
        public  int AirlineId { get; set; }
        [InverseProperty(nameof(Airline.Transactions ))]
        public Airline Airlines { get; set; } = null!;

    }
}
