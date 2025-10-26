using BusXAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusXAPI.Persistence.Context
{
    public class BusXDbContext : DbContext
    {


        public BusXDbContext(DbContextOptions<BusXDbContext> options)
                  : base(options)
        {
        }
        public DbSet<Station> Stations { get; set; }
        public DbSet<Journey> Journeys { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<BusLayout> BusLayouts { get; set; }
        public DbSet<SeatCell> SeatCells { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(@"Data Source=C:\Users\Monster\source\repos\BUSX\BusXAPI\Data\BusX.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Journey -> FromStation
            modelBuilder.Entity<Journey>()
                .HasOne(j => j.FromStation)
                .WithMany(s => s.Departures)   // Departures koleksiyonu ile eşle
                .HasForeignKey(j => j.FromStationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Journey -> ToStation
            modelBuilder.Entity<Journey>()
                .HasOne(j => j.ToStation)
                .WithMany(s => s.Arrivals)     // Arrivals koleksiyonu ile eşle
                .HasForeignKey(j => j.ToStationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Journey -> BusLayout
            modelBuilder.Entity<Journey>()
                .HasOne(j => j.BusLayout)
                .WithMany(b => b.Journeys)     // BusLayout sınıfında Journeys koleksiyonu olmalı
                .HasForeignKey(j => j.BusLayoutId)
                .OnDelete(DeleteBehavior.Restrict);

            // SeatCell -> BusLayout
            modelBuilder.Entity<SeatCell>()
                .HasOne(s => s.BusLayout)
                .WithMany(b => b.SeatCells)
                .HasForeignKey(s => s.BusLayoutId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ticket -> Journey
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Journey)
                .WithMany(j => j.Tickets)
                .HasForeignKey(t => t.JourneyId)
                .OnDelete(DeleteBehavior.Cascade);

            // SeatCellType enum conversion
            modelBuilder.Entity<SeatCell>()
                .Property(s => s.Type)
                .HasConversion<string>();
        }

    }

}
