using System.Data;
using Dapper;
using ECommerce.users.model;

namespace ECommerce.users;

public class UserRepository
{
    private readonly IDbConnection _connection;
    
    public UserRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public Task<IEnumerable<UserEntity>> GetAllAsync()
    {
        var sql = "SELECT * FROM users WHERE is_active = true";
        
        return _connection.QueryAsync<UserEntity>(sql);
    }
    
    public Task<UserEntity?> GetByIdAsync(long id)
    {
        var sql = "SELECT * FROM users WHERE id = @Id AND is_active = true";

        return _connection.QueryFirstOrDefaultAsync<UserEntity>(sql, new { Id = id });
    }
    
    public Task<UserEntity?> GetUserByUsernameAsync(string username)
    {
        var sql = "SELECT * FROM users WHERE username = @Username AND is_active = true";
        
        return _connection.QueryFirstOrDefaultAsync<UserEntity>(sql, new { Username = username });
    }

    public Task<UserEntity?> SaveAsync(UserEntity user)
    {
        var sql = "INSERT INTO users (USERNAME, PASSWORD)VALUES (@Username, @Password) RETURNING *";
        
        return _connection.QueryFirstOrDefaultAsync<UserEntity>(sql, user);
    }

    public Task DeleteAsync(long id)
    {
        var sql = """
                  UPDATE users 
                  SET is_active = false 
                  WHERE id = @Id
                  """;

        return _connection.ExecuteAsync(sql, new { Id = id });
    }
    
    public Task<UserEntity?> UpdateAsync(long id, UserEntity user)
    {
        var sql = """
                  UPDATE users 
                  SET username = @Username ,
                  password = @Password
                  WHERE id = @Id AND is_active = true
                  RETURNING *
                  """;
        
        return _connection.QueryFirstOrDefaultAsync<UserEntity>(sql, new
        {
            Username = user.Username,
            Password = user.Password,
            Id = id
        });
    }
}