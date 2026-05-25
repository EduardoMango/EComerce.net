using System.Security.Authentication;
using ECommerce.auth.model;
using ECommerce.users;

namespace ECommerce.auth;

public class AuthService
{
    private readonly JwtProvider _jwtProvider;
    private readonly UserRepository _userRepository;
    
    public AuthService(JwtProvider jwtProvider, UserRepository userRepository)
    {
        _jwtProvider = jwtProvider;
        _userRepository = userRepository;
    }

    public async Task<LoginResponse?> Authenticate(LoginRequest loginRequest)
    {
        var user = await _userRepository.GetUserByUsernameAsync(loginRequest.Username);

        if (user is null) return null;

        if(BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password)){
            return new LoginResponse(_jwtProvider.GenerateToken(user));
        }

        return null;
    }
}