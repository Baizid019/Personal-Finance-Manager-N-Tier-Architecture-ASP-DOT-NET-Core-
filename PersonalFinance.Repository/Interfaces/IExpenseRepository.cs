using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinance.Data.Entities;

namespace PersonalFinance.Repository.Interfaces;

public interface IExpenseRepository
{
    Task<IEnumerable<Expense>> GetAllWithCategoryAsync();
    Task<Expense?> GetByIdWithCategoryAsync(int id);
    Task AddAsync(Expense expense);
    Task UpdateAsync(Expense expense);
    Task DeleteAsync(int id);
    Task<IEnumerable<Expense>> GetRecentExpensesAsync(int count);
    Task<decimal> GetTotalExpensesForMonthAsync(int year, int month);
}