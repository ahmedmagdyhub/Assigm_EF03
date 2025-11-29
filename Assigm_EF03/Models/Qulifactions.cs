using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.Models
{
    [Owned ]
    [PrimaryKey(nameof(Qulifaction), nameof(EmployeeId))]
    internal class Qulifactions
    {
        public  string Qulifaction { get; set; }
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        [InverseProperty(nameof(Employee.Qulifactionss))]
        public Employee Employees { get; set; } = null!;
    }
}
