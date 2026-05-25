using ECommerce.users.model;

namespace ECommerce.users;


public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users");

        group.MapGet("/", (UserService service) => service.GetAllUsers());

        group.MapGet("/{id:long}", (long id, UserService service) => service.GetUserById(id));

        group.MapPost("/", (UserRequest newUser, UserService service) => service.SaveUser(newUser));

        group.MapDelete("/{id:long}", (long id, UserService service) => service.DeleteUser(id));

        group.MapPut("/{id:long}", (long id, UserRequest user, UserService service) => service.UpdateUser(id, user));

        return group;
    }
}

 