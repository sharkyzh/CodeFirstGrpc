using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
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

namespace GrpcCodeFirst.Benchmarks;

/// <summary>
/// RPC 性能基准测试配置
/// 使用内存内 gRPC 通道进行测试，避免网络开销
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, launchCount: 1, warmupCount: 3, iterationCount: 5)]
public class RpcBenchmarks
{
    private WebApplication? _app;
    private GrpcChannel? _channel;
    private IGreeterService? _client;

    /// <summary>
    /// 全局设置 - 启动内存内 gRPC 服务器
    /// </summary>
    [GlobalSetup]
    public async Task SetupAsync()
    {
        // 创建内存内 Kestrel 服务器
        var builder = WebApplication.CreateBuilder();

        // 配置内存内端点
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenLocalhost(5002, listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http2;
            });
        });

        // 添加 gRPC 服务
        builder.Services.AddCodeFirstGrpc();
        builder.Services.AddSingleton<IGreeterService, GreeterService>();

        // 禁用日志以减少干扰
        builder.Logging.ClearProviders();

        _app = builder.Build();

        // 映射 gRPC 服务
        _app.MapCodeFirstGrpcReflectionService();
        _app.MapGrpcService<IGreeterService>();

        // 启动服务器
        await _app.StartAsync();

        // 创建 gRPC 通道
        _channel = GrpcChannel.ForAddress("http://localhost:5002", new GrpcChannelOptions
        {
            HttpHandler = new SocketsHttpHandler
            {
                // 启用 HTTP/2 不加密（仅用于测试）
                EnableMultipleHttp2Connections = true,
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(5)
            }
        });

        // 创建客户端
        _client = _channel.CreateGrpcService<IGreeterService>();
    }

    /// <summary>
    /// 一元 RPC 基准测试
    /// </summary>
    [Benchmark(Baseline = true)]
    public async Task<HelloReply> UnaryRpc()
    {
        return await _client!.SayHello(new HelloRequest { Name = "Benchmark" });
    }

    /// <summary>
    /// 服务器流式 RPC 基准测试
    /// 接收 10 个消息
    /// </summary>
    [Benchmark]
    public async Task<int> ServerStreamingRpc()
    {
        var count = 0;

        await foreach (var _ in _client!.StreamServerTime())
        {
            count++;
            if (count >= 10)
            {
                break;
            }
        }

        return count;

    }

    /// <summary>
    /// 客户端流式 RPC 基准测试
    /// 发送 100 个数字
    /// </summary>
    [Benchmark]
    public async Task<SumResult> ClientStreamingRpc()
    {
        async IAsyncEnumerable<NumberSequence> GenerateNumbers()
        {
            for (int i = 1; i <= 100; i++)
            {
                yield return new NumberSequence(i);
            }
        }

        return await _client!.SumNumbers(GenerateNumbers());
    }

    /// <summary>
    /// 双向流式 RPC 基准测试
    /// 发送并接收 10 条消息
    /// </summary>
    [Benchmark]
    public async Task<int> BidirectionalStreamingRpc()
    {
        async IAsyncEnumerable<ChatMessage> GenerateMessages()
        {
            for (int i = 0; i < 10; i++)
            {
                yield return new ChatMessage("Benchmark", $"Message {i}", DateTime.Now);
            }
        }

        var count = 0;
        await foreach (var _ in _client!.Chat(GenerateMessages()))
        {
            count++;
        }

        return count;
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    [GlobalCleanup]
    public async Task CleanupAsync()
    {
        _channel?.Dispose();

        if (_app != null)
        {
            await _app.StopAsync();
            await _app.DisposeAsync();
        }
    }
}

/// <summary>
/// 程序入口点
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        BenchmarkRunner.Run<RpcBenchmarks>(args: args);
    }
}
