using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.Models;

namespace NedSwiss.EF.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<CashFlow> CashFlow { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Revenue> Revenues { get; set; }
        public DbSet<Core.Models.Task> Task { get; set; }




        // In ApplicationDbContext.cs

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // --- Relationships ---
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.ApplicationUser)
                .HasForeignKey<Employee>(e => e.ApplicationUserId);

            builder.Entity<Employee>()
                .HasMany(e => e.Tasks)
                .WithOne(t => t.AssignedEmployee)
                .HasForeignKey(t => t.AssignedEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Client>()
                .HasMany(c => c.Tasks)
                .WithOne(t => t.Client)
                .HasForeignKey(t => t.ClientId)
                .OnDelete(DeleteBehavior.SetNull);


            // --- Indexes ---

            // Client Indexes
            builder.Entity<Client>(entity =>
            {
                entity.HasIndex(c => c.Name).HasDatabaseName("IX_Client_Name");
                entity.HasIndex(c => c.Category).HasDatabaseName("IX_Client_Category");
                entity.HasIndex(c => c.CreatedAt).HasDatabaseName("IX_Client_CreatedAt");
                entity.HasIndex(c => new { c.Category, c.Name }).HasDatabaseName("IX_Client_Category_Name");
            });

            // Employee Indexes
            builder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.ApplicationUserId).IsUnique().HasDatabaseName("IX_Employee_ApplicationUserId");
                entity.HasIndex(e => e.Name).HasDatabaseName("IX_Employee_Name");
                entity.HasIndex(e => new { e.IsActive, e.Name }).HasDatabaseName("IX_Employee_IsActive_Name");
                entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Employee_CreatedAt");
            });

            // Task Indexes (Corrected - without IsDeleted)
            builder.Entity<Core.Models.Task>(entity =>
            {
                // Foreign Keys
                entity.HasIndex(t => t.ClientId).HasDatabaseName("IX_Task_ClientId");
                entity.HasIndex(t => t.AssignedEmployeeId).HasDatabaseName("IX_Task_AssignedEmployeeId");

                // For filtering/sorting by status
                entity.HasIndex(t => t.TaskStatus).HasDatabaseName("IX_Task_Status");
                // For filtering/sorting by priority
                entity.HasIndex(t => t.Priority).HasDatabaseName("IX_Task_Priority");
                // For sorting by deadline and main list view
                entity.HasIndex(t => t.Deadline).HasDatabaseName("IX_Task_Deadline");
                // For filtering by responsible employee
                entity.HasIndex(t => t.Responsible).HasDatabaseName("IX_Task_Responsible");
                // For archive based on DoneAt
                entity.HasIndex(t => t.DoneAt)
                      .HasFilter("[DoneAt] IS NOT NULL") // Keep if your DB supports it for nullable DoneAt
                      .HasDatabaseName("IX_Task_DoneAt_NotNull");

                // Composite indexes reflecting common query patterns without IsDeleted
                // Example: If tasks are often queried by their status and then ordered by deadline:
                entity.HasIndex(t => new { t.TaskStatus, t.Deadline }).HasDatabaseName("IX_Task_Status_Deadline");
                // Example: If tasks for a specific responsible person are often viewed:
                entity.HasIndex(t => new { t.Responsible, t.Deadline }).HasDatabaseName("IX_Task_Responsible_Deadline");
            });

            // Revenue Indexes
            builder.Entity<Revenue>(entity =>
            {
                entity.HasIndex(r => r.Date).HasDatabaseName("IX_Revenue_Date");
                entity.HasIndex(r => new { r.PaymentMethod, r.Date }).HasDatabaseName("IX_Revenue_PaymentMethod_Date");
                entity.HasIndex(r => new { r.Status, r.Date }).HasDatabaseName("IX_Revenue_Status_Date");
                entity.HasIndex(r => r.ClientName).HasDatabaseName("IX_Revenue_ClientName");
                // entity.HasIndex(r => r.ClientId).HasDatabaseName("IX_Revenue_ClientId"); // If you add ClientId FK
            });

            // Expense Indexes
            builder.Entity<Expense>(entity =>
            {
                entity.HasIndex(e => e.Date).HasDatabaseName("IX_Expense_Date");
                entity.HasIndex(e => new { e.PaymentMethod, e.Date }).HasDatabaseName("IX_Expense_PaymentMethod_Date");
                entity.HasIndex(e => new { e.Status, e.Date }).HasDatabaseName("IX_Expense_Status_Date");
                entity.HasIndex(e => e.SupplierName).HasDatabaseName("IX_Expense_SupplierName");
            });

            // CashFlow Indexes
            builder.Entity<CashFlow>(entity =>
            {
                entity.HasIndex(cf => cf.Date).HasDatabaseName("IX_CashFlow_Date");
            });
        }
    }
}
