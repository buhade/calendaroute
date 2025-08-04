using Calendaroute_Net.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection.Emit;
using System.Web;



public class AppDbContext : DbContext
{
    public AppDbContext()
        : base("Server=(LocalDb)\\MSSQLLocalDB;Database=Calendaroute;Trusted_Connection=True;") // App.config'deki bağlantı adı
    {
    }

    public DbSet<Country> Country { get; set; }
    public DbSet<User> Users { get; set; }
    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>().HasKey(c => c.Id);
        modelBuilder.Entity<Country>().ToTable("country");

        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<User>().ToTable("users");
    }
}


