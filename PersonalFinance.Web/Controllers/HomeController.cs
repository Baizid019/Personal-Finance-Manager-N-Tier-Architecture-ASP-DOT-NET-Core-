using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PersonalFinance.Service.Interfaces;
using PersonalFinance.Web.Models;

namespace PersonalFinance.Web.Controllers;

public class HomeController : Controller
{
    private readonly IExpenseService _expenseService;

    public HomeController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new SummaryViewModel
        {
            CurrentMonthTotal = await _expenseService.GetCurrentMonthTotalAsync(),
            TotalExpensesByCategory = await _expenseService.GetTotalExpensesPerCategoryAsync(),
            RecentExpenses = await _expenseService.GetRecentExpensesAsync(5)
        };

        return View(model);
    }
}