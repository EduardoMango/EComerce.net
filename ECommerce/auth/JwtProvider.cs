using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.users.model;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.auth;

public class JwtProvider(IConfiguration configuration)
{
    public string GenerateToken(UserEntity user)
    {
        // Traemos los datos de la configuracion
        var secretKey = configuration["Jwt:Secret"];
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];

        // Creamos los claims que van en el token
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        
        // Creamos la key para firmar el token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        
        // Definimos el algoritmo de firmas, SHA256 es el estandar
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Creamos el token
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2), // Tiempo de vida del token
            signingCredentials: credentials);
        
        // Serializamos el token a un string plano
        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }
}