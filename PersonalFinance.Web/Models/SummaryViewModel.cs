using System.Collections.Generic;
using PersonalFinance.Service.Dtos;

namespace PersonalFinance.Web.Models;

public class SummaryViewModel
{
    public decimal CurrentMonthTotal { get; set; }
    public Dictionary<string, decimal> TotalExpensesByCategory { get; set; } = new();
    public IEnumerable<ExpenseDto> RecentExpenses { get; set; } = new List<ExpenseDto>();
}