using System.ComponentModel.DataAnnotations;

namespace ECommerce.products.model;

public record ProductRequest
{
    [Required]
    [MinLength(3)]
    public string Name { get; init; } = string.Empty;
    [Required]
    [Range(0, 1000000)]
    public decimal Price { get; init; }
    [Required]
    [Range(0, 1000000)]
    public int Stock { get; init; }
    
    [Required]
    public string Description { get; init; } = string.Empty;
    [Required]
    public int CategoryId { get; init; }
}