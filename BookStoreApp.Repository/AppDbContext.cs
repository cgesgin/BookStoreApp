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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" , DisplayOrder = 1},
                new Category { Id = 2, Name = "Non-Fiction" , DisplayOrder = 2},
                new Category { Id = 3, Name = "Science Fiction" , DisplayOrder = 3},
                new Category { Id = 4, Name = "Fantasy" , DisplayOrder = 4}
            );
        }
    }
}