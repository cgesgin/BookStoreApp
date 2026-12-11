using BookStoreApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApp.Core.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
