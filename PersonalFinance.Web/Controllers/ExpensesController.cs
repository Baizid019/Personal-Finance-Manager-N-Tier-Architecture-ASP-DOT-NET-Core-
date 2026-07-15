using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinance.Service.Dtos;
using PersonalFinance.Service.Interfaces;
using PersonalFinance.Web.Models;

namespace PersonalFinance.Web.Controllers;

public class ExpensesController : Controller
{
    private readonly IExpenseService _expenseService;
    private readonly ICategoryService _categoryService;
    private readonly IWebHostEnvironment _environment;

    public ExpensesController(IExpenseService expenseService, ICategoryService categoryService, IWebHostEnvironment environment)
    {
        _expenseService = expenseService;
        _categoryService = categoryService;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var expenses = await _expenseService.GetAllExpensesAsync();
        return View(expenses);
    }

    public async Task<IActionResult> Create()
    {
        var model = new ExpenseViewModel
        {
            Categories = await GetCategorySelectList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExpenseViewModel model)
    {
        if (model.ReceiptFile != null)
        {
            ValidateReceipt(model.ReceiptFile);
        }

        if (ModelState.IsValid)
        {
            string? uniqueFileName = await SaveReceiptAsync(model.ReceiptFile);

            var dto = new ExpenseDto(0, model.Title, model.Amount, model.Date, model.Notes, uniqueFileName, model.CategoryId, null);
            await _expenseService.CreateExpenseAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        model.Categories = await GetCategorySelectList();
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var expense = await _expenseService.GetExpenseByIdAsync(id);
        if (expense == null) return NotFound();

        var model = new ExpenseViewModel
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            Date = expense.Date,
            Notes = expense.Notes,
            ExistingReceiptPath = expense.ReceiptPath,
            CategoryId = expense.CategoryId,
            Categories = await GetCategorySelectList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExpenseViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (model.ReceiptFile != null)
        {
            ValidateReceipt(model.ReceiptFile);
        }

        if (ModelState.IsValid)
        {
            string? receiptPath = model.ExistingReceiptPath;

            if (model.ReceiptFile != null)
            {
                // Delete previous physical file if it exists
                DeleteReceiptFile(model.ExistingReceiptPath);
                receiptPath = await SaveReceiptAsync(model.ReceiptFile);
            }

            var dto = new ExpenseDto(model.Id, model.Title, model.Amount, model.Date, model.Notes, receiptPath, model.CategoryId, null);
            await _expenseService.UpdateExpenseAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        model.Categories = await GetCategorySelectList();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var expense = await _expenseService.GetExpenseByIdAsync(id);
        if (expense != null)
        {
            DeleteReceiptFile(expense.ReceiptPath);
            await _expenseService.DeleteExpenseAsync(id);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> GetCategorySelectList()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
    }

    private void ValidateReceipt(IFormFile file)
    {
        var allowedExtensions = new[] { ".jpg", ".png", ".jpeg" };
        var ext = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(ext))
        {
            ModelState.AddModelError("ReceiptFile", "Only .jpg and .png files are accepted.");
        }

        if (file.Length > 2 * 1024 * 1024) // Limit strictly to 2MB
        {
            ModelState.AddModelError("ReceiptFile", "Maximum file size allowed is 2MB.");
        }
    }

    private async Task<string?> SaveReceiptAsync(IFormFile? file)
    {
        if (file == null) return null;

        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using var fileStream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(fileStream);

        return "/uploads/" + uniqueFileName;
    }

    private void DeleteReceiptFile(string? path)
    {
        if (string.IsNullOrEmpty(path)) return;

        var fullPath = Path.Combine(_environment.WebRootPath, path.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}