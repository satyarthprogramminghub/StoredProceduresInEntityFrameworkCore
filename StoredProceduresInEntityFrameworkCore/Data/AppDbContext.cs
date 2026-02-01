using Microsoft.EntityFrameworkCore;
using StoredProceduresInEntityFrameworkCore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoredProceduresInEntityFrameworkCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().ToTable("Employees");
        }
    }
}
