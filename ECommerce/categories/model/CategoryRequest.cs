using System.ComponentModel.DataAnnotations;

namespace ECommerce.categories.model;

public record CategoryRequest()
{
    [Required]
    [MinLength(3)]
    public string Name { get; init; } = string.Empty;
    [Required]
    [MinLength(20)]
    public string Description { get; init; } = string.Empty;
}
