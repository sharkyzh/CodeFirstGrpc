using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace GrpcCodeFirst.Server.Services;

/// <summary>
/// JWT Token 认证服务
/// </summary>
public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    /// <summary>
    /// 初始化 AuthService 的新实例
    /// </summary>
    public AuthService(IConfiguration configuration, ILogger<AuthService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// 生成 JWT Token
    /// </summary>
    /// <param name="userName">用户名</param>
    /// <returns>JWT Token 字符串</returns>
    public string GenerateToken(string userName)
    {
        _logger.LogInformation("为用户 {UserName} 生成 JWT Token", userName);

        // 创建安全密钥（必须与 Program.cs 中的配置一致）
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("your-secret-key-here-at-least-32-characters"));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // 创建声明
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userName),
            new Claim(JwtRegisteredClaimNames.UniqueName, userName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, userName)
        };

        // 创建 Token
        var token = new JwtSecurityToken(
            issuer: "GrpcCodeFirst",
            audience: "GrpcCodeFirst.Client",
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        _logger.LogInformation("JWT Token 生成成功，用户: {UserName}, 过期时间: {Expiration}",
            userName, token.ValidTo);

        return tokenString;
    }
}
