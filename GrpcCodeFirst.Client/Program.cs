using Grpc.Core;
using Grpc.Net.Client;
using GrpcCodeFirst.Client.Interceptors;
using GrpcCodeFirst.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProtoBuf.Grpc.Client;
using System.Net.Http.Json;
using Grpc.Core.Interceptors;

namespace GrpcCodeFirst.Client;

/// <summary>
/// Token 服务，用于获取和管理 JWT Token
/// </summary>
public class TokenService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TokenService> _logger;
    private string? _cachedToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    /// <summary>
    /// 初始化 TokenService 实例
    /// </summary>
    public TokenService(HttpClient httpClient, ILogger<TokenService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// 获取有效的 JWT Token（带缓存）
    /// </summary>
    public async Task<string> GetTokenAsync(string userName = "testuser")
    {
        // 如果缓存的 Token 还有效，直接返回
        if (!string.IsNullOrEmpty(_cachedToken) && DateTime.Now < _tokenExpiry)
        {
            _logger.LogDebug("使用缓存的 JWT Token");
            return _cachedToken;
        }

        _logger.LogInformation("正在从 /login 端点获取 JWT Token...");

        try
        {
            var response = await _httpClient.PostAsJsonAsync("/login", new { UserName = userName });
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            _cachedToken = result?.Token ?? throw new InvalidOperationException("服务器返回的 Token 为空");

            // 设置 Token 过期时间（提前 5 分钟过期以确保安全）
            _tokenExpiry = DateTime.Now.AddHours(2).AddMinutes(-5);

            _logger.LogInformation("JWT Token 获取成功，有效期至: {Expiry}", _tokenExpiry);
            return _cachedToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取 JWT Token 失败");
            throw;
        }
    }
}

/// <summary>
/// 登录响应
/// </summary>
public record LoginResponse(string Token);

/// <summary>
/// 客户端应用程序入口点
/// </summary>
class Program
{
    /// <summary>
    /// 应用程序主入口方法
    /// </summary>
    /// <param name="args">命令行参数</param>
    static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // 配置 HTTP 客户端用于调用 /login
        builder.Services.AddHttpClient<TokenService>(client =>
        {
            var serverUrl = builder.Configuration["Grpc:ServerUrl"] ?? "https://localhost:5001";
            client.BaseAddress = new Uri(serverUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
        });

        // 注册 TokenService
        builder.Services.AddSingleton<TokenService>();

        // 配置 gRPC 通道（使用 CallCredentials 自动附加 Token）
        builder.Services.AddSingleton<GrpcChannel>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var tokenService = provider.GetRequiredService<TokenService>();
            var serverUrl = configuration["Grpc:ServerUrl"] ?? "https://localhost:5001";

            var credentials = CallCredentials.FromInterceptor(async (context, metadata) =>
            {
                try
                {
                    var token = await tokenService.GetTokenAsync();
                    metadata.Add("Authorization", $"Bearer {token}");
                }
                catch (Exception ex)
                {
                    // 如果获取 Token 失败，记录错误但允许调用继续（服务器会返回 401）
                    var logger = provider.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "获取 JWT Token 失败，请求将不包含认证信息");
                }
            });

            return GrpcChannel.ForAddress(serverUrl, new GrpcChannelOptions
            {
                HttpHandler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
                },
                Credentials = ChannelCredentials.Create(new SslCredentials(), credentials)
            });
        });

        // 注册 gRPC 客户端（带拦截器）
        builder.Services.AddScoped<IGreeterService>(provider =>
        {
            var channel = provider.GetRequiredService<GrpcChannel>();
            var interceptor = new ClientLoggingInterceptor();
            var callInvoker = channel.Intercept(interceptor);
            return GrpcClientFactory.CreateGrpcService<IGreeterService>(callInvoker);
        });

        // 添加托管服务
        builder.Services.AddHostedService<GrpcClientWorker>();

        var host = builder.Build();
        host.Run();
    }
}
