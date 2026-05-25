using ECommerce.categories;
using ECommerce.categories.model;
using ECommerce.products.model;

namespace ECommerce.products;

public class ProductService
{
    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    
    public ProductService(ProductRepository productRepository, CategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }
    
    public async Task<IEnumerable<ProductResponse>> GetAllProducts()
    {
        var products = await _productRepository.GetAllAsync();
        var categories = await _categoryRepository.GetAllAsync();
        
        var categoryDictionary = categories.ToDictionary(c => c.Id, c => c.ToResponse());

        return products
            .Where(p => p.IsAvailable)
            .Select(p => p.ToResponse(categoryDictionary[p.CategoryId]));
    }
    
    public async Task<ProductResponse?> GetProductById(long id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        var category = await _categoryRepository.GetByIdAsync(product?.CategoryId ?? 0);

        return product?.ToResponse(category!.ToResponse());
    }
    
    public async Task<ProductResponse?> SaveProduct(ProductRequest product)
    {
        var category = await _categoryRepository.GetByIdAsync(product.CategoryId);

        if (category is null)
            return null;
        
        var saved = await _productRepository.SaveAsync(product.ToEntity());
        
        return saved?.ToResponse(category.ToResponse());
    }
    
    public async Task DeleteProduct(long id)
    {
        await _productRepository.DeleteAsync(id);
    }
    
    public async Task<ProductResponse?> UpdateProduct(long id, ProductRequest product)
    {
        var updated = await _productRepository.UpdateAsync(id, product.ToEntity());
        var category = await _categoryRepository.GetByIdAsync(product.CategoryId);

        return category is null ? null : updated?.ToResponse(category.ToResponse());
    }
}