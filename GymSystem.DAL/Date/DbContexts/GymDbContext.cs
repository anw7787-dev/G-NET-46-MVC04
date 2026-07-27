using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using GymSystem.DAL.Date.Configrations;

namespace GymSystem.DAL.Date.DbContexts
{
    public class GymDbContext : DbContext

    { 
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
             
        }

        public GymDbContext()
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=DESKTOP-D0Q00HU\\AHMEDANWER;Database=GymSystemG01;Trusted_Connection=True;TrustServerCertificate=True;");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<Plan>(new PlanConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Menbership> Menberships { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Trainer> Trainees { get; set; }

    }
}
