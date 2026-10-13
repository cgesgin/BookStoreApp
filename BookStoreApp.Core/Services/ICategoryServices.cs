using BookStoreApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStoreApp.Core.Services
{
    public interface ICategoryServices
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task<Category> AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}
