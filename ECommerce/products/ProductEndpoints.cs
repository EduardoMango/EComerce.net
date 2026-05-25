using ECommerce.products.model;

namespace ECommerce.products;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        // Add master route for all endpoints
        var group = app.MapGroup("/api/products");

        
        group.MapGet("/", async (ProductService service) =>
        {
            var products = await service.GetAllProducts();
            return Results.Ok(products);
        });

        // 2. Endpoint GET BY ID
        group.MapGet("/{id:long}", async (long id, ProductService service) =>
        {
            var product = await service.GetProductById(id);
            
            
            return product is null ? Results.NotFound(new { Message = $"Product with ID: {id} not found." }) : // 404
                Results.Ok(product); // 200 OK
        });

        group.MapPost("/", async (ProductRequest newProduct,ProductService service) =>
        {
            Console.WriteLine(newProduct);
            var product = await service.SaveProduct(newProduct);
                
            
            return product is null ? Results.NotFound(new { Message = $"Product  {newProduct} not saved." }) : Results.Created("/api/products",product);
        }).RequireAuthorization();

        group.MapDelete("/{id:long}", async (long id, ProductService service) =>
        {
            await service.DeleteProduct(id);
            return Results.NoContent();
        }).RequireAuthorization();

        group.MapPut("/{id:long}", async (long id, ProductRequest product, ProductService service) =>
        {
            var updatedProduct = await service.UpdateProduct(id,product);
            
            return updatedProduct is null ? Results.NotFound(new { Message = $"Product with ID: {id} not found." }) : // 404
                Results.Ok(updatedProduct); // 200 OK   
        }).RequireAuthorization();

        return app;
    }
}