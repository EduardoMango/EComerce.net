using ECommerce.users.model;

namespace ECommerce.users;

public class UserService(UserRepository userRepository)
{
    private readonly UserRepository _userRepository = userRepository;

    public async Task<IEnumerable<UserResponse>> GetAllUsers()
    {
        var userEntities = await _userRepository.GetAllAsync();
        
        return userEntities.Select(u => u.ToResponse());
    }

    public async Task<UserResponse?> GetUserById(long id)
    {
        var userEntity = await _userRepository.GetByIdAsync(id);
        
        return userEntity?.ToResponse();
    }

    public async Task<UserResponse?> SaveUser(UserRequest user)
    {
        var saved = await _userRepository.SaveAsync(user.ToEntity());
        
        return saved?.ToResponse();   
    }

    public async Task DeleteUser(long id)
    {
        await _userRepository.DeleteAsync(id);
    }
    
    public async Task<UserResponse?> UpdateUser(long id, UserRequest user)
    {
        var updated = await _userRepository.UpdateAsync(id, user.ToEntity());
        
        return updated?.ToResponse();  
    }
}