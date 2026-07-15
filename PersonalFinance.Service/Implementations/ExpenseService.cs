using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinance.Data.Entities;
using PersonalFinance.Repository.Interfaces;
using PersonalFinance.Service.Dtos;
using PersonalFinance.Service.Interfaces;

namespace PersonalFinance.Service.Implementations;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepo;

    public ExpenseService(IExpenseRepository expenseRepo)
    {
        _expenseRepo = expenseRepo;
    }

    public async Task<IEnumerable<ExpenseDto>> GetAllExpensesAsync()
    {
        var expenses = await _expenseRepo.GetAllWithCategoryAsync();
        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> GetExpenseByIdAsync(int id)
    {
        var expense = await _expenseRepo.GetByIdWithCategoryAsync(id);
        return expense == null ? null : MapToDto(expense);
    }

    public async Task CreateExpenseAsync(ExpenseDto dto)
    {
        await _expenseRepo.AddAsync(MapToEntity(dto));
    }

    public async Task UpdateExpenseAsync(ExpenseDto dto)
    {
        await _expenseRepo.UpdateAsync(MapToEntity(dto));
    }

    public async Task DeleteExpenseAsync(int id)
    {
        await _expenseRepo.DeleteAsync(id);
    }

    public async Task<decimal> GetCurrentMonthTotalAsync()
    {
        var now = DateTime.Now;
        return await _expenseRepo.GetTotalExpensesForMonthAsync(now.Year, now.Month);
    }

    public async Task<IEnumerable<ExpenseDto>> GetRecentExpensesAsync(int count)
    {
        var expenses = await _expenseRepo.GetRecentExpensesAsync(count);
        return expenses.Select(MapToDto);
    }

    public async Task<Dictionary<string, decimal>> GetTotalExpensesPerCategoryAsync()
    {
        var expenses = await _expenseRepo.GetAllWithCategoryAsync();
        return expenses
            .GroupBy(e => e.Category?.Name ?? "Uncategorized")
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
    }

    // Helper mapping methods
    private static ExpenseDto MapToDto(Expense e) =>
        new(
            e.Id,
            e.Title,
            e.Amount,
            e.Date,
            e.Notes,
            e.ReceiptPath,
            e.CategoryId,
            e.Category?.Name
        );

    private static Expense MapToEntity(ExpenseDto dto) =>
        new()
        {
            Id = dto.Id,
            Title = dto.Title,
            Amount = dto.Amount,
            Date = dto.Date,
            Notes = dto.Notes,
            ReceiptPath = dto.ReceiptPath,
            CategoryId = dto.CategoryId
        };
}