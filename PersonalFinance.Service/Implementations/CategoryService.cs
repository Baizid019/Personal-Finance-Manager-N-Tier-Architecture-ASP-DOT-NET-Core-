using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PersonalFinance.Data.Entities;
using PersonalFinance.Repository.Interfaces;
using PersonalFinance.Service.Dtos;
using PersonalFinance.Service.Interfaces;

namespace PersonalFinance.Service.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepo;

    public CategoryService(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Description));
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var c = await _categoryRepo.GetByIdAsync(id);
        return c == null ? null : new CategoryDto(c.Id, c.Name, c.Description);
    }

    public async Task CreateCategoryAsync(CategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };
        await _categoryRepo.AddAsync(category);
    }

    public async Task UpdateCategoryAsync(CategoryDto dto)
    {
        var category = new Category
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description
        };
        await _categoryRepo.UpdateAsync(category);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        if (await _categoryRepo.HasLinkedExpensesAsync(id))
        {
            return false; // Business logic: Block deletion if expenses are connected
        }

        await _categoryRepo.DeleteAsync(id);
        return true;
    }
}