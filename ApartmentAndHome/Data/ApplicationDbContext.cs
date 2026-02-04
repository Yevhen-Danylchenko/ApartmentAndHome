using ApartmentAndHome.Models;
using Microsoft.EntityFrameworkCore;



namespace ApartmentAndHome.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Deal> Deals { get; set; }
        public DbSet<Report> Reports { get; set; }
    }
}

//dotnet ef migrations add InitialCreate
//dotnet ef database update
