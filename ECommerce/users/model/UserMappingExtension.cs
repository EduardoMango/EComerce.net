namespace ECommerce.users.model;

public static class UserMappingExtension
{
    public static UserEntity ToEntity(this UserRequest source)
    {
        return new UserEntity
        {
            Username = source.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(source.Password),
        };
    }

    public static UserResponse ToResponse(this UserEntity source)
    {
        return new UserResponse
        {
            Id = source.Id,
            Username = source.Username,
            Role = source.Role
        };
    }
}