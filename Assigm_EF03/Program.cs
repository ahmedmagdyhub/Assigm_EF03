using Assigm_EF03.DbContextDatabase;
using Assigm_EF03.Models;

namespace Assigm_EF03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using DbContextAirline dbcontext = new DbContextAirline();
            #region Airline
            var airline01 = new Airline()
            {
                Id =1,
                Name = "EgyptAir",
                Cont_Person = "Ahmed Ali",
                Address = "Cairo"
            };
            var phones01 = new Phones
            {
                phone = "0123456789"
              ,
                AirlineId = airline01.Id
            };
            var phones02 = new Phones
            {
                phone = "0113654789"
              ,
                AirlineId = airline01.Id
            };

            dbcontext.Airlines.Add(airline01);
            dbcontext.Set<Phones>().Add(phones01);
            dbcontext.Set<Phones>().Add(phones02);
            dbcontext.SaveChanges();
            #endregion
            #region Aircraft

            var aircraft01 = new AirCraft()
            {
                Id  =10,
                Model = "Model01",
                Capacity = 180,
                AirlineID = airline01.Id
            };
            dbcontext.airCrafts.Add(aircraft01);
            dbcontext.SaveChanges();
            #endregion
            #region Transaction
            var transaction = new Transaction ()
            {
                amount = 5000,
                Description = "Tickets",
                AirlineId = airline01 .Id

            };
            dbcontext.Transactions.Add(transaction);
            dbcontext.SaveChanges();
            #endregion 

            var employees = dbcontext.Employees.Where(E => E.Name = "EgyptAir").ToList();

            var trans = dbcontext.Transactions.Where(T => T.AirlineId = 1).
                Select(T => new { T.Id, T => T.Description, T => T.amount }).ToList();


            var result = dbcontext.Employees.GroupBy(E => E.AirlineID).Select(G => new { Airline = G.Key, Count = G.Count() }).ToList();


            var aircraft = dbcontext.airCrafts.FirstOrDefault(A => A.Model == "Model01");
            aircraft.Capacity == 200;
            dbcontext.SaveChanges();

            var oldTrans = dbcontext.Transactions.Where(T => T.Date < new DateTime(2020, 1, 1));
            dbcontext.Transactions.Remove(oldTrans);
            dbcontext.SaveChanges();


            var route = new Route
            {
                Origin = "Cairo",
                Distination = "Dubai",
                Classification = "International",
                Distance = "240"

            };
            dbcontext .Routes.Add(route);
            dbcontext .SaveChanges();





        }
    }
}
