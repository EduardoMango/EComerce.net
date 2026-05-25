using ECommerce.categories.model;

namespace ECommerce.products.model;

public record ProductResponse
{
    
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public bool IsAvailable { get; init; }
    public string Description { get; init; } = string.Empty;
    public required CategoryResponse CategoryResponse { get; init; }
}