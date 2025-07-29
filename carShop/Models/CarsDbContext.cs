using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShop.Data.Models
{
    // 1:1 between dbSet/entity class/table/repository
    // Testing: a) same dbcontext, different physical provider b) inherited dbContext, override DbSet c) interface-based CRUD mocks (repository layer)
    // Transactions? Unit of Work? a) in DbContext b) in Repository
    public class CarsDbContext : DbContext
    {
        private string connStr;
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<Owner> Owners { get; set; }

        public CarsDbContext(string connStr)
        {
            this.connStr = connStr;
            this.Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseSqlServer(connStr)
                    .LogTo(Console.WriteLine)
                    .EnableSensitiveDataLogging(true);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            Brand bmw = new Brand() { Name = "BMW", Id = 1 };
            Brand audi = new Brand() { Name = "Audi", Id = 2 };
            Brand citroen = new Brand() { Name = "Citroen", Id = 3 };
            Car car1 = new Car() { Id = 1, BrandId = bmw.Id, Model = "i8", Price = 90000 };
            Car car2 = new Car() { Id = 2, BrandId = bmw.Id, Model = "116d", Price = 20000 };
            Car car3 = new Car() { Id = 3, BrandId = audi.Id, Model = "A4", Price = 40000 };
            Car car4 = new Car() { Id = 4, BrandId = audi.Id, Model = "S5", Price = 60000 };
            Car car5 = new Car() { Id = 5, BrandId = citroen.Id, Model = "C3", Price = 50000 };
            Car car6 = new Car() { Id = 6, BrandId = citroen.Id, Model = "C4", Price = 30000 };
            Owner owner1 = new Owner() { Id = 1, Name = "Alex", Age = 18 };
            Owner owner2 = new Owner() { Id = 2, Name = "Max", Age = 22 };
            Owner owner3 = new Owner() { Id = 3, Name = "Mike", Age = 34 };
            
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasData(bmw, audi, citroen);
            });

            modelBuilder.Entity<Car>(entity =>
            {
                entity
                    .HasOne(car => car.Brand)
                    .WithMany(brand => brand.Cars)
                    .HasForeignKey(car => car.BrandId);
                
                entity
                    .HasOne(car => car.Owner)
                    .WithMany(owner => owner.Cars)
                    .HasForeignKey(car => car.OwnerId);

                entity.HasData(car1, car2, car3, car4, car5, car6);
            });

            modelBuilder.Entity<Owner>(entity =>
            {
                entity.HasData(owner1, owner2, owner3);
            });
        }
    }
}
