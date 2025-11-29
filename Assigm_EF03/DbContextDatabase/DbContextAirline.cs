using Assigm_EF03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF03.DbContextDatabase
{
    internal class DbContextAirline : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {



            optionsBuilder.UseSqlServer("Server=.;Database=AirLineDB03;Trusted_Connection=True;TrustServerCertificate=true");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Crew>().ToTable(nameof(AirCraft)).HasKey(A => A.AircraftId);

            modelBuilder.Entity<AirCraft>().HasOne(A => A.Crews).WithOne(C => C.AirCrafts).
                HasForeignKey<Crew>(C => C.AircraftId);


            //modelBuilder.Entity<Employee>().HasMany(E => E.Qulifactionss);
            //modelBuilder.Entity<Airline>().HasMany(A => A.Phoness);

            modelBuilder.Entity<AircraftRoute >()
               .HasKey(A => new
               {
                   A.AircraftId,
                   A.RouteId 
               });

            modelBuilder.Entity<Phones>()
               .HasKey(P => new
               {
                   P.AirlineId,
                   P.phone
               });

            modelBuilder.Entity<Qulifactions>()
               .HasKey(Q => new
               {
                   Q.Qulifaction,
                   Q.EmployeeId
               });



        }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Employee> Employees  { get; set; }
        public DbSet<AirCraft> airCrafts { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Transaction> Transactions  { get; set; }

        public DbSet<Crew> Crews  { get; set; }
        //public DbSet<Phones > Phones { get; set; }
        //public DbSet<Qulifactions> Qulifactions { get; set; }




    }
}
