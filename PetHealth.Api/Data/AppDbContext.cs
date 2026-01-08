using Microsoft.EntityFrameworkCore;
using PetHealth.Api.Models.Domain;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PetHealth.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<Vaccination> Vaccinations => Set<Vaccination>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<User>("Admin")
                .HasValue<User>("User")
                .HasValue<User>("Vet");

            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);
            modelBuilder.Entity<Pet>()
                .HasKey(p => p.PetId);
            modelBuilder.Entity<Veterinarian>()
                .HasKey(v => v.Id);
            modelBuilder.Entity<Appointment>()
                .HasKey(v => v.Id);
            modelBuilder.Entity<MedicalRecord>()
                .HasKey(mr => mr.MedicalRecordId);
            modelBuilder.Entity<Vaccination>()
                .HasKey(v => v.VaccinationId);
            modelBuilder.Entity<Notification>()
                .HasKey(n => n.NotificationId);

            //Validation
            modelBuilder.Entity<User>()
             .Property(p => p.Name)
    .IsRequired()
    .HasMaxLength(100)
    .HasColumnType("nvarchar");
            modelBuilder.Entity<Pet>()
            .Property(p => p.Name)
   .IsRequired()
   .HasMaxLength(100)
   .HasColumnType("nvarchar");

            modelBuilder.Entity<Veterinarian>()
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar");

            modelBuilder.Entity<Vaccination>()
                .Property(v => v.VaccineName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar");

            //Fluent API to configure relationships
            //        modelBuilder.Entity<Parent>()
            //.HasMany(parent => parent.Children)
            //.WithOne(child => child.Parent)
            //.HasForeignKey(child => child.ParentId);
            //        This configures a One-to - Many relationship

            modelBuilder.Entity<User>()
               .HasMany(u => u.Pets)
            .WithOne(p => p.Owner)
            .HasForeignKey(p => p.OwnerId);

            modelBuilder.Entity<Pet>()
                .HasMany(p => p.Appointments)
                .WithOne(v => v.Pet)
                .HasForeignKey(v => v.PetId);

            modelBuilder.Entity<Pet>()
                .HasMany(p => p.Vaccinations)
                .WithOne(v => v.Pet)
                .HasForeignKey(v => v.PetId);
            modelBuilder.Entity<Pet>()
                .HasMany(p => p.MedicalRecords)
                .WithOne(mr => mr.Pet)             
               .HasForeignKey(mr =>mr.PetId );


            modelBuilder.Entity<Veterinarian>()
                .HasMany(v => v.MedicalRecords)
                .WithOne(mr => mr.Vet)
                .HasForeignKey(mr => mr.VetId);
            modelBuilder.Entity<Veterinarian>()
                .HasMany(v => v.Appointments)
                .WithOne(a => a.Veterinarian)
                .HasForeignKey(a => a.VeterinarianId);


            modelBuilder.Entity<User>()
                .HasMany(u => u.Notifications)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserId);


          
        }
    }
}
