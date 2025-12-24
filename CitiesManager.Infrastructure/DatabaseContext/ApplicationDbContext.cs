using CitiesManager.Core.Identity;
using CitiesManager.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CitiesManager.Infrastructure.DatabaseContext
{
    public class ApplicationDbContext    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions options):base (options)
        {
            
        }

        public ApplicationDbContext()
        {

        }

        public virtual DbSet<City> Cities { get; set; }


        //override methid for seeding
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<City>().HasData(new City() { CityId = Guid.Parse("158ADA03-A407-4F28-B4CF-21B73230487D"),CityName="New Delhi" });
            modelBuilder.Entity<City>().HasData(new City() { CityId = Guid.Parse("94B21E4A-9F9C-4826-B150-5CE6E613EA28"),CityName="Ghaziabad" });
        }
    }
}
