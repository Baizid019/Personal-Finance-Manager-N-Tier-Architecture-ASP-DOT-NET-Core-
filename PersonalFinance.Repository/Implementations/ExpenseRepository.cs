using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.Data.Context;
using PersonalFinance.Data.Entities;
using PersonalFinance.Repository.Interfaces;

namespace PersonalFinance.Repository.Implementations;

public class ExpenseRepository : IExpenseRepository
{
    private readonly FinanceDbContext _context;

    public ExpenseRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Expense>> GetAllWithCategoryAsync()
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .ToListAsync();
    }

    public async Task<Expense?> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Expense expense)
    {
        await _context.Expenses.AddAsync(expense);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Expense expense)
    {
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Expense>> GetRecentExpensesAsync(int count)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .OrderByDescending(e => e.Date)
            .Take(count)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalExpensesForMonthAsync(int year, int month)
    {
        return await _context.Expenses
            .Where(e => e.Date.Year == year && e.Date.Month == month)
            .SumAsync(e => e.Amount);
    }
}