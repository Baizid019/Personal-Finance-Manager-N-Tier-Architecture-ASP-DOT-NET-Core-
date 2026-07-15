using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PersonalFinance.Web.Models;

public class ExpenseViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    public string? Notes { get; set; }

    public string? ExistingReceiptPath { get; set; }

    [Display(Name = "Receipt Image")]
    public IFormFile? ReceiptFile { get; set; }

    [Required(ErrorMessage = "Please select a Category")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    // Dropdown list generation
    public IEnumerable<SelectListItem>? Categories { get; set; }
}