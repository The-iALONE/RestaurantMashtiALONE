using System.Data.Entity.Migrations;
using DomainModle.Migrations;
using DomainModle.Models;

namespace DomainModle.Storage
{
    public class SqlServerStorage : IStorage
    {
        public void Initialize()
        {
            using (var db = new RestaurantMashtiAloneContext())
            {
                bool isNewDatabase = !db.Database.Exists();

                var migrator = new DbMigrator(new Configuration());
                migrator.Update();

                if (isNewDatabase)
                {
                    db.Employees.Add(new Employee
                    {
                        UserName = "admin",
                        Password = "admin123",
                        FirstName = "Demo",
                        LastName = "User",
                        isActive = true
                    });
                    db.SaveChanges();
                }
            }
        }
    }
}
