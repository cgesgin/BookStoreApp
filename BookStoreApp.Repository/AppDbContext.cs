using BookStoreApp.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApp.Repository
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" , DisplayOrder = 1},
                new Category { Id = 2, Name = "Non-Fiction" , DisplayOrder = 2},
                new Category { Id = 3, Name = "Science Fiction" , DisplayOrder = 3},
                new Category { Id = 4, Name = "Fantasy" , DisplayOrder = 4}
            );
            
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Title = "Book 1", Description = "Description 1", ISBN = "ISBN1", Author = "Author 1", ListPrice = 10.99, Price = 9.99, Price50 = 8.99, Price100 = 7.99, CategoryId = 1 },
                new Product { Id = 2, Title = "Book 2", Description = "Description 2", ISBN = "ISBN2", Author = "Author 2", ListPrice = 15.99, Price = 14.99, Price50 = 13.99, Price100 = 12.99, CategoryId = 2 }
            );
        }
    }
}