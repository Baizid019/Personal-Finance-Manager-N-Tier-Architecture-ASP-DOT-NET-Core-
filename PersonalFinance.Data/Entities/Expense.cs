using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinance.Data.Entities;

public class Expense
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime Date { get; set; }

    public string? Notes { get; set; }

    public string? ReceiptPath { get; set; }

    [Required]
    public int CategoryId { get; set; }

    // Navigation Property
    [ForeignKey(nameof(CategoryId))]
    public virtual Category? Category { get; set; }
}