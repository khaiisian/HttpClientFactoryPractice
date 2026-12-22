using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HttpClientFactoryPractice.Db.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblItem> TblItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblItem>(entity =>
        {
            entity.HasKey(e => e.ItemId);

            entity.ToTable("Tbl_Item");

            entity.Property(e => e.ItemName).HasMaxLength(250);
            entity.Property(e => e.ItemPrice).HasColumnType("decimal(18, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
