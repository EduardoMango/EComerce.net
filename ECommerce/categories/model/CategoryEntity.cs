namespace ECommerce.categories.model;

public record CategoryEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}