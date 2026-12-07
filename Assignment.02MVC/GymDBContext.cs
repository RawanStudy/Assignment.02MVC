using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Assignment._02MVC
{
    public class GymDBContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=GymManagement;Trusted_Connection=true;TrustServerCertification=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder .ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Memberships { get; set; }
    
        public DbSet<Plan> Plans { get; set; }
    }
}
