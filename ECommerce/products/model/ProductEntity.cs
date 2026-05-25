namespace ECommerce.products.model;

public record ProductEntity
{
    // Usamos { get; init; } para que sigan siendo inmutables (solo se setean al crearse)
    // Dapper con Records de una sola linea, genera un constructor que se basa en el orden de los elementos
    // Si la base de datos lo devuelve en ligero orden diferente, se rompe. Usando el record asi, se evita eso.
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public bool IsAvailable { get; init; }
    public string Description { get; init; } = string.Empty;
    public int CategoryId { get; init; }
}