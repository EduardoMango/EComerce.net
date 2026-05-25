using System.Data;
using Dapper;
using ECommerce.categories.model;

namespace ECommerce.categories;

public class CategoryRepository
{
    private readonly IDbConnection _connection;
    
    public CategoryRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<IEnumerable<CategoryEntity>> GetAllAsync()
    {
        var sql = "SELECT * from categories";

        return await _connection.QueryAsync<CategoryEntity>(sql);
    }

    public async Task<CategoryEntity?> GetByIdAsync(long id)
    {
        var sql = "SELECT * FROM categories WHERE id = @Id";

        return await _connection.QueryFirstOrDefaultAsync<CategoryEntity>(sql, new { Id = id });
    }

    public async Task<CategoryEntity?> SaveAsync(CategoryEntity category)
    {
        var sql = "INSERT INTO categories (name,description) VALUES (@Name, @Description) returning id , name, description";
        
        return await _connection.QueryFirstOrDefaultAsync<CategoryEntity>(sql, category);
    }
    
    public async Task DeleteAsync(long id)
    {
        var sql = "DELETE FROM categories WHERE id = @Id";

        await _connection.QueryAsync(sql, new { Id = id });
    }

    public async Task<CategoryEntity?> UpdateAsync(long id, CategoryEntity category)
    {
        var sql = """
                  UPDATE categories 
                  SET name = @Name, 
                      description = @Description 
                  WHERE id = @Id
                  RETURNING *;
                  """;

        return await _connection.QueryFirstOrDefaultAsync(sql, new
        {
            Id = id,
            Name = category.Name,
            Description = category.Description
        });
    }

}