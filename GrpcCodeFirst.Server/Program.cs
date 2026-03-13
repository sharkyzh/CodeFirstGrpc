using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Server.Configuration;
using GrpcCodeFirst.Server.Interceptors;
using GrpcCodeFirst.Server.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProtoBuf.Grpc.Server;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using System.Text;

namespace GrpcCodeFirst.Server;

/// <summary>
/// 程序入口点
/// </summary>
public class Program
{
    /// <summary>
    /// 主方法
    /// </summary>
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console(new JsonFormatter())
            .WriteTo.File("logs/grpc-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        try
        {
            Log.Information("Starting gRPC Server");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.UseSerilog();

            // 配置 GrpcOptions（支持热重载）
            builder.Services.Configure<GrpcOptions>(
                builder.Configuration.GetSection("GrpcOptions"));

            // 注册拦截器
            builder.Services.AddSingleton<LoggingInterceptor>();
            builder.Services.AddSingleton<ErrorHandlingInterceptor>();

            // 添加 Code-First gRPC 服务（配置拦截器）
            builder.Services.AddCodeFirstGrpc(options =>
            {
                options.EnableDetailedErrors = true;
                options.Interceptors.Add<LoggingInterceptor>();
                options.Interceptors.Add<ErrorHandlingInterceptor>();
            });

            // 添加 Code-First 反射服务
            builder.Services.AddCodeFirstGrpcReflection();

            // 注册服务实现
            builder.Services.AddScoped<IGreeterService, GreeterService>();
            builder.Services.AddSingleton<AuthService>();

            builder.Services.AddScoped<IGreeterService, GreeterService>();

            // 配置 JWT 认证
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = "GrpcCodeFirst",
                        ValidAudience = "GrpcCodeFirst.Client",
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes("your-secret-key-here-at-least-32-characters"))
                    };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // 使用认证和授权中间件
            app.UseAuthentication();
            app.UseAuthorization();

            // 注册 gRPC 服务（[Authorize] 特性保护）
            app.MapGrpcService<GreeterService>();

            // 添加 /login HTTP 端点（允许匿名访问）
            app.MapPost("/login", (LoginRequest request, AuthService authService) =>
            {
                if (string.IsNullOrWhiteSpace(request.UserName))
                {
                    return Results.BadRequest(new { error = "用户名不能为空" });
                }

                var token = authService.GenerateToken(request.UserName);
                return Results.Ok(new LoginResponse(token));
            });

            app.MapGrpcService<GreeterService>();

            // 注册反射服务（用于 Postman 调试）
            app.MapCodeFirstGrpcReflectionService();

            // 健康检查端点（允许匿名访问）
            app.MapGet("/", () => "gRPC Code-First Server is running!");

            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Server terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
/// <summary>
/// 登录请求
/// </summary>
public record LoginRequest(string UserName);

/// <summary>
/// 登录响应
/// </summary>
public record LoginResponse(string Token);

