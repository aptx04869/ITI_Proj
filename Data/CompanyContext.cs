using EmployeeProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeProject.Data
{
    public class CompanyContext : DbContext
    {
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Project> Projects => Set<Project>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=company.db");
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Department (1) -> (Many) Employee with SetNull on delete
            modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);


            // Employee <-> Project (Many-to-Many)
            modelBuilder.Entity<Employee>()
            .HasMany(e => e.Projects)
            .WithMany(p => p.Employees)
            .UsingEntity<Dictionary<string, object>>(
            "EmployeeProject",
            j => j
            .HasOne<Project>()
            .WithMany()
            .HasForeignKey("ProjectId")
            .OnDelete(DeleteBehavior.Cascade),
            j => j
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey("EmployeeId")
            .OnDelete(DeleteBehavior.Cascade),
            j =>
            {
                j.HasKey("EmployeeId", "ProjectId");
                j.ToTable("EmployeeProjects");
            });


            // Optional: simple seed
            modelBuilder.Entity<Department>().HasData(
            new Department { DepartmentId = 1, Name = "IT" },
            new Department { DepartmentId = 2, Name = "HR" }
            );
            modelBuilder.Entity<Project>().HasData(
            new Project { ProjectId = 1, Title = "Website Revamp" },
            new Project { ProjectId = 2, Title = "Mobile App" }
            );
        }
    }
}
