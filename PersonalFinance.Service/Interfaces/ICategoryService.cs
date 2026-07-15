using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinance.Service.Dtos;

namespace PersonalFinance.Service.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task CreateCategoryAsync(CategoryDto categoryDto);
    Task UpdateCategoryAsync(CategoryDto categoryDto);
    Task<bool> DeleteCategoryAsync(int id); // Returns false if category has linked expenses
}