using Grpc.Net.Client;
using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using ProtoBuf.Grpc.Client;

namespace GrpcCodeFirst.Tests.Integration;

/// <summary>
/// gRPC 服务器测试夹具
/// </summary>
public class GrpcServerFixture : WebApplicationFactory<Server.Program>, IAsyncLifetime
{
    /// <summary>
    /// gRPC 通道
    /// </summary>
    public GrpcChannel Channel { get; private set; } = null!;

    /// <summary>
    /// 配置 Web 主机
    /// </summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 测试配置
        });
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public async Task InitializeAsync()
    {
        var client = CreateDefaultClient();
        Channel = GrpcChannel.ForAddress(client.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = client
        });
        await Task.CompletedTask;
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public new async Task DisposeAsync()
    {
        Channel?.Dispose();
        await base.DisposeAsync();
    }
}
