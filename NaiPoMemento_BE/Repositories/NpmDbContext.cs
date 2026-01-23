using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class NpmDbContext : DbContext
    {
        public NpmDbContext(DbContextOptions<NpmDbContext> options) : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        //    string connectionStringFile = environment == "Development"
        //        ? "connectionstrings.Development.json"
        //        : "connectionstrings.Production.json";

        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        IConfigurationRoot configuration = new ConfigurationBuilder()
        //            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
        //            .AddJsonFile(connectionStringFile, true, true)
        //            .Build();
        //        var connectionString = configuration.GetConnectionString("NpmDB");
        //        optionsBuilder.UseSqlServer(connectionString);
        //    }
        //}

        public virtual DbSet<Anniversary> Anniversaries { get; set; }
        public virtual DbSet<AnniversaryUser> AnniversaryUsers { get; set; }
        public virtual DbSet<Diary> Diaries { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<Note> Notes { get; set; }
        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /* ============================
               Anniversary ↔ User (M-M)
               ============================ */

            modelBuilder.Entity<AnniversaryUser>(entity =>
            {
                // Composite unique constraint (no duplicate user in same anniversary)
                entity.HasIndex(x => new { x.AnniversaryId, x.UserId })
                      .IsUnique();

                entity.HasOne(x => x.Anniversary)
                      .WithMany(a => a.AnniversaryUsers)
                      .HasForeignKey(x => x.AnniversaryId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.User)
                      .WithMany(u => u.AnniversaryUsers)
                      .HasForeignKey(x => x.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            /* ============================
               Anniversary → Notifications
               ============================ */

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Anniversary)
                .WithMany(a => a.Notifications)
                .HasForeignKey(n => n.AnniversaryId)
                .OnDelete(DeleteBehavior.Cascade);

            /* ============================
               Event → Notifications
               ============================ */

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Event)
                .WithMany(e => e.Notifications)
                .HasForeignKey(n => n.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            /* ============================
               Event → Notes
               ============================ */

            modelBuilder.Entity<Note>()
                .HasOne(n => n.Event)
                .WithMany(e => e.Notes)
                .HasForeignKey(n => n.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            /* ============================
               User → Events
               ============================ */

            modelBuilder.Entity<Event>()
                .HasOne(e => e.User)
                .WithMany(u => u.Events)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            /* ============================
               User → Diaries
               ============================ */

            modelBuilder.Entity<Diary>()
                .HasOne(d => d.User)
                .WithMany(u => u.Diaries)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            ///* ============================
            //   Optional safety constraint:
            //   Notification target
            //   ============================ */

            //modelBuilder.Entity<Notification>()
            //    .HasCheckConstraint(
            //        "CK_Notification_Target",
            //        "(AnniversaryId IS NOT NULL AND EventId IS NULL) OR (AnniversaryId IS NULL AND EventId IS NOT NULL)"
            //    );
        }
    }
}
