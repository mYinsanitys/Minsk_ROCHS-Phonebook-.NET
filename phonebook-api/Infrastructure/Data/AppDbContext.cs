using Microsoft.EntityFrameworkCore;
using phonebook_api.Domain.Entities;
using System.Data;
using System.Numerics;

namespace phonebook_api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Phone> Phones => Set<Phone>();
        public DbSet<PhoneType> PhoneTypes => Set<PhoneType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Contact>().ToTable("contacts");
            modelBuilder.Entity<Phone>().ToTable("phones");
            modelBuilder.Entity<PhoneType>().ToTable("phone_types");

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasData(
                    new Role { Id = 1, Name = "ADMIN" },
                    new Role { Id = 2, Name = "USER" }
                );
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Username)
                    .HasColumnName("username")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.Password)
                    .HasColumnName("password")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Enabled)
                    .HasColumnName("enabled")
                    .HasDefaultValue(true)
                    .IsRequired();

                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id")
                    .IsRequired();

                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();

                entity.HasOne(e => e.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FirstName)
                    .HasColumnName("first_name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.LastName)
                    .HasColumnName("last_name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.MiddleName)
                    .HasColumnName("middle_name")
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(150);
            });

            modelBuilder.Entity<PhoneType>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasData(
                    new PhoneType { Id = 1, Name = "MOBILE" },
                    new PhoneType { Id = 2, Name = "HOME" },
                    new PhoneType { Id = 3, Name = "WORK" }
                );
            });

            modelBuilder.Entity<Phone>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Number)
                    .HasColumnName("number")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.ContactId)
                    .HasColumnName("contact_id")
                    .IsRequired();

                entity.Property(e => e.PhoneTypeId)
                    .HasColumnName("phone_type_id")
                    .IsRequired();

                entity.HasOne(e => e.Contact)
                    .WithMany(c => c.Phones)
                    .HasForeignKey(e => e.ContactId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PhoneType)
                    .WithMany(t => t.Phones)
                    .HasForeignKey(e => e.PhoneTypeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}