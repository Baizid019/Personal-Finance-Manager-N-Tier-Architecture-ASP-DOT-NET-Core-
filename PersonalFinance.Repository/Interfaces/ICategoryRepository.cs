using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinance.Data.Entities;

namespace PersonalFinance.Repository.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    Task<bool> HasLinkedExpensesAsync(int id);
}