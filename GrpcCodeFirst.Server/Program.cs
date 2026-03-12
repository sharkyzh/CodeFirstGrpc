using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Server.Services;
using ProtoBuf.Grpc.Server;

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
        var builder = WebApplication.CreateBuilder(args);

        // 添加 Code-First gRPC 服务
        builder.Services.AddCodeFirstGrpc(options =>
        {
            options.EnableDetailedErrors = true;
        });

        // 添加 Code-First 反射服务
        builder.Services.AddCodeFirstGrpcReflection();

        // 注册服务实现
        builder.Services.AddScoped<IGreeterService, GreeterService>();

        var app = builder.Build();

        // 注册 gRPC 服务
        app.MapGrpcService<GreeterService>();

        // 注册反射服务（用于 Postman 调试）
        app.MapCodeFirstGrpcReflectionService();

        // 健康检查端点
        app.MapGet("/", () => "gRPC Code-First Server is running!");

        app.Run();
    }
}
