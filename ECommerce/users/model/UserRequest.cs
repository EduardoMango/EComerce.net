using System.ComponentModel.DataAnnotations;

namespace ECommerce.users.model;

public record UserRequest()
{
    [Required]
    [MinLength(8)]
    public string Username { get; init; } = string.Empty;
    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;
}