using ECommerce.categories.model;

namespace ECommerce.products.model;

public static class ProductMappingExtensions
{
    public static ProductEntity ToEntity( this ProductRequest source)
    {
        return new ProductEntity
        {
            Name = source.Name,
            Price = source.Price,
            Stock = source.Stock,
            Description = source.Description,
            CategoryId = source.CategoryId
        };
    }

    public static ProductResponse ToResponse(this ProductEntity target, CategoryResponse category)
    {
        return new ProductResponse
        {
            Id = target.Id,
            Name = target.Name,
            Price = target.Price,
            Stock = target.Stock,
            IsAvailable = target.IsAvailable,
            Description = target.Description,
            CategoryResponse = category
        };
    }
}