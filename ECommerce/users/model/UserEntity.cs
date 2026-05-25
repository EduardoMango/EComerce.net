namespace ECommerce.users.model;

public record UserEntity()
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public DateTimeOffset CreationDate { get; init; } = DateTimeOffset.Now;
    public bool IsActive { get; init; } = true;
    public string Role { get; init; } = string.Empty;
}