using ECommerce.categories.model;

namespace ECommerce.categories;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories");

        group.MapGet("/", async (CategoryService service) =>
                Results.Ok(await service.GetAllCategories())
        );

        group.MapGet("/{id:long}", async (long id,CategoryService service) =>
        {
            var category = await service.GetCategoryById(id);
            
            return category is null ? Results.NotFound() : Results.Ok(category);
        });
        
        group.MapPost("/", async (CategoryRequest category, CategoryService service) =>
        {
            var saved = await service.SaveCategory(category);
            
            return saved is null ? Results.NotFound() : Results.Created("/api/categories",saved);
        }).RequireAuthorization();
        
        group.MapDelete("/{id:long}", async (long id, CategoryService service) => await service.DeleteCategory(id)).RequireAuthorization();    
        
        group.MapPut("/{id:long}", async (long id, CategoryRequest category, CategoryService service) =>
        {
            var saved =  await service.UpdateCategory(id, category);
            
            return saved is null ? Results.NotFound() : Results.Ok(saved);
        }).RequireAuthorization();
        return app;
    }
}