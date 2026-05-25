using ECommerce.categories.model;

namespace ECommerce.categories;

public class CategoryService
{
    private readonly CategoryRepository _categoryRepository;
    
    public CategoryService(CategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    
    public async Task<IEnumerable<CategoryResponse>> GetAllCategories()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(c => c.ToResponse());
    }
    
    public async Task<CategoryResponse?> GetCategoryById(long id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        
        return category?.ToResponse();
    }

    public async Task<CategoryResponse?> SaveCategory(CategoryRequest category)
    {
        var saved = await _categoryRepository.SaveAsync(category.ToEntity());
        
        return saved?.ToResponse();
    }

    public async Task DeleteCategory(long id)
    {
        await _categoryRepository.DeleteAsync(id);
    }
    
    public async Task<CategoryResponse?> UpdateCategory(long id, CategoryRequest category)
    {
        var updated = await _categoryRepository.UpdateAsync(id, category.ToEntity());

        return updated?.ToResponse();
    }
}