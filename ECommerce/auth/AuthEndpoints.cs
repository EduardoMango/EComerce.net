using ECommerce.auth.model;

namespace ECommerce.auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", async (LoginRequest loginRequest, AuthService service) =>
        {
            var response = await service.Authenticate(loginRequest);
            
            return response is null ? Results.Unauthorized() : Results.Ok(response);
        });



        return app;
    }
}