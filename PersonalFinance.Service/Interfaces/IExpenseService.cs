using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinance.Service.Dtos;

namespace PersonalFinance.Service.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetAllExpensesAsync();
    Task<ExpenseDto?> GetExpenseByIdAsync(int id);
    Task CreateExpenseAsync(ExpenseDto expenseDto);
    Task UpdateExpenseAsync(ExpenseDto expenseDto);
    Task DeleteExpenseAsync(int id);
    Task<decimal> GetCurrentMonthTotalAsync();
    Task<IEnumerable<ExpenseDto>> GetRecentExpensesAsync(int count);
    Task<Dictionary<string, decimal>> GetTotalExpensesPerCategoryAsync();
}