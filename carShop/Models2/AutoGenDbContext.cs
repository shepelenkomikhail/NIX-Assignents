using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Data.Models2;

public partial class AutoGenDbContext : DbContext
{
    public AutoGenDbContext()
    {
    }

    public AutoGenDbContext(DbContextOptions<AutoGenDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\lecturer\\__GIT\\code-samples\\szabozs\\CarShopDemo\\CarShop.Data\\CarsDatabase.mdf;Integrated Security=True;MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasIndex(e => e.BrandId, "IX_Cars_BrandId");

            entity.Property(e => e.Model).HasMaxLength(100);

            entity.HasOne(d => d.Brand).WithMany(p => p.Cars).HasForeignKey(d => d.BrandId);
        });

        Brand bmw = new Brand() { Name = "BMW", Id = 1 };
        Brand audi = new Brand() { Name = "Audi", Id = 2 };
        Brand citroen = new Brand() { Name = "Citroen", Id = 3 };
        Car car1 = new Car() { Id = 1, BrandId = bmw.Id, Model = "i8", Price = 90000 };
        Car car2 = new Car() { Id = 2, BrandId = bmw.Id, Model = "116d", Price = 20000 };
        Car car3 = new Car() { Id = 3, BrandId = audi.Id, Model = "A4", Price = 40000 };
        Car car4 = new Car() { Id = 4, BrandId = audi.Id, Model = "S5", Price = 60000 };
        Car car5 = new Car() { Id = 5, BrandId = citroen.Id, Model = "C3", Price = 50000 };
        Car car6 = new Car() { Id = 6, BrandId = citroen.Id, Model = "C4", Price = 30000 };

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasData(bmw, audi, citroen);
        });
        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasData(car1, car2, car3, car4, car5, car6);
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
