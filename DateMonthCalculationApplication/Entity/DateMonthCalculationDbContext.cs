using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DateMonthCalculationApplication.Entity;

public partial class DateMonthCalculationDbContext : DbContext
{
    public DateMonthCalculationDbContext()
    {
    }

    public DateMonthCalculationDbContext(DbContextOptions<DateMonthCalculationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CalculationResult> CalculationResults { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.0.2;Database=DateMonthCalculationDB;User Id=test;Password=test;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CalculationResult>(entity =>
        {
            entity.ToTable("CalculationResult");

            entity.Property(e => e.InputData).HasMaxLength(100);
            entity.Property(e => e.OutputData).HasMaxLength(500);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
