using System;

namespace PersonalFinance.Service.Dtos;

public record ExpenseDto(
    int Id,
    string Title,
    decimal Amount,
    DateTime Date,
    string? Notes,
    string? ReceiptPath,
    int CategoryId,
    string? CategoryName
);