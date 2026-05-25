using System.Data;
using Dapper;
using ECommerce.products.model;

namespace ECommerce.products;

public class ProductRepository
{
    private readonly IDbConnection _connection;
    
    public ProductRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<IEnumerable<ProductEntity>> GetAllAsync()
    {
        var sql = "SELECT * FROM products";
        
        return await _connection.QueryAsync<ProductEntity>(sql);
    }


    public async Task<ProductEntity?> GetByIdAsync(long id)
    {
        var sql = "SELECT * FROM products WHERE id = @Id";
        
        
        return await _connection.QueryFirstOrDefaultAsync<ProductEntity>(sql, new { Id = id });
    }

    public async Task<ProductEntity?> SaveAsync(ProductEntity product)
    {
        var sql = "INSERT INTO products (name, price, stock, description, category_id) VALUES (@Name, @Price, @Stock, @Description, @CategoryId) RETURNING id, name, price, stock, is_available, description, category_id";
        
        return await _connection.QueryFirstOrDefaultAsync<ProductEntity>(sql, product);
    }
    
    public async Task DeleteAsync(long id)
    {
        var sql = """
                  UPDATE products 
                  SET is_available = false 
                  WHERE id = @Id
                  """;
        
        await _connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<ProductEntity?> UpdateAsync(long id, ProductEntity product)
    {
        var sql = """
                  UPDATE products 
                  SET name = @Name, 
                      price = @Price, 
                      stock = @Stock, 
                      description = @Description,
                      category_id = @CategoryId
                  WHERE id = @Id
                  RETURNING *;
                  """;

        return await _connection.QueryFirstOrDefaultAsync<ProductEntity>(sql, new 
        { 
            Id = id,                
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            IsAvailable = product.IsAvailable,
            Description = product.Description,
            CategoryId = product.CategoryId
        });
    }


}