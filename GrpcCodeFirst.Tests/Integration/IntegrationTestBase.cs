using Grpc.Core;
using Grpc.Net.Client;
using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using GrpcCodeFirst.Server.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProtoBuf.Grpc.Client;
using ProtoBuf.Grpc.Server;

namespace GrpcCodeFirst.Tests.Integration;

/// <summary>
/// gRPC 集成测试基类
/// </summary>
public class IntegrationTestBase : IAsyncDisposable
{
    /// <summary>
    /// Web 应用程序
    /// </summary>
    protected WebApplication App { get; }
    /// <summary>
    /// gRPC 通道
    /// </summary>
    protected GrpcChannel Channel { get; }
    /// <summary>
    /// gRPC 服务客户端
    /// </summary>
    protected IGreeterService Client { get; }

    /// <summary>
    /// 初始化集成测试基类
    /// </summary>
    public IntegrationTestBase()
    {
        // 创建 WebApplicationBuilder
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenLocalhost(0, listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http2;
            });
        });

        // 添加 gRPC 服务
        builder.Services.AddCodeFirstGrpc();
        builder.Services.AddCodeFirstGrpcReflection();
        builder.Services.AddScoped<IGreeterService, GreeterService>();
        builder.Services.AddLogging(logging => logging.ClearProviders());

        App = builder.Build();
        App.MapGrpcService<GreeterService>();
        App.MapCodeFirstGrpcReflectionService();

        // 启动服务器
        App.StartAsync().Wait();

        // 获取实际端口
        var address = App.Urls.FirstOrDefault() ?? "http://localhost:0";
        var uri = new Uri(address);
        var port = uri.Port;

        // 创建 gRPC 客户端
        var client = new HttpClient
        {
            BaseAddress = new Uri($"http://localhost:{port}")
        };

        Channel = GrpcChannel.ForAddress(client.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = client
        });

        Client = Channel.CreateGrpcService<IGreeterService>();
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        Channel?.Dispose();
        await App.StopAsync();
    }
}
