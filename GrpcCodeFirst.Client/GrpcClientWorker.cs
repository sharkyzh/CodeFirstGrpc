using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GrpcCodeFirst.Client;

/// <summary>
/// gRPC 客户端工作器
/// </summary>
public class GrpcClientWorker : IHostedService
{
    private readonly IGreeterService _client;
    private readonly ILogger<GrpcClientWorker> _logger;

    /// <summary>
    /// 初始化 GrpcClientWorker 实例
    /// </summary>
    /// <param name="client">gRPC 客户端服务</param>
    /// <param name="logger">日志记录器</param>
    public GrpcClientWorker(IGreeterService client, ILogger<GrpcClientWorker> logger)
    {
        _client = client;
        _logger = logger;
    }

    /// <summary>
    /// 启动服务时执行
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("gRPC 客户端启动");

        try
        {
            // 测试一元 RPC
            await TestUnaryRpc(cancellationToken);

            // 测试服务器流式 RPC
            await TestServerStreamingRpc(cancellationToken);

            // 测试客户端流式 RPC
            await TestClientStreamingRpc(cancellationToken);

            // 测试双向流式 RPC
            await TestBidirectionalStreamingRpc(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "调用 gRPC 服务时出错");
        }
    }

    /// <summary>
    /// 测试一元 RPC
    /// </summary>
    private async Task TestUnaryRpc(CancellationToken cancellationToken)
    {
        _logger.LogInformation("\n=== 测试一元 RPC ===");
        var reply = await _client.SayHello(new HelloRequest { Name = "World" });
        _logger.LogInformation("响应: {Message}", reply.Message);
    }

    /// <summary>
    /// 测试服务器流式 RPC
    /// </summary>
    private async Task TestServerStreamingRpc(CancellationToken cancellationToken)
    {
        _logger.LogInformation("\n=== 测试服务器流式 RPC（取前 5 个）===");
        var count = 0;
        await foreach (var tick in _client.StreamServerTime())
        {
            _logger.LogInformation(
                "时间戳 {TickNumber}: {Timestamp:HH:mm:ss}",
                tick.TickNumber,
                tick.Timestamp);

            if (++count >= 5)
            {
                break;
            }
        }
    }

    /// <summary>
    /// 生成数字序列
    /// </summary>
    private static async IAsyncEnumerable<NumberSequence> GenerateNumbers()
    {
        for (int i = 1; i <= 10; i++)
        {
            yield return new NumberSequence(i);
            await Task.Delay(100);
        }
    }

    /// <summary>
    /// 测试客户端流式 RPC
    /// </summary>
    private async Task TestClientStreamingRpc(CancellationToken cancellationToken)
    {
        _logger.LogInformation("\n=== 测试客户端流式 RPC ===");
        var sumResult = await _client.SumNumbers(GenerateNumbers());
        _logger.LogInformation(
            "总和: {Sum}, 数量: {Count}",
            sumResult.Sum,
            sumResult.Count);
    }

    /// <summary>
    /// 生成聊天消息
    /// </summary>
    private static async IAsyncEnumerable<ChatMessage> GenerateMessages()
    {
        for (int i = 1; i <= 3; i++)
        {
            yield return new ChatMessage("Client", $"消息 {i}", DateTime.Now);
            await Task.Delay(500);
        }
    }

    /// <summary>
    /// 测试双向流式 RPC
    /// </summary>
    private async Task TestBidirectionalStreamingRpc(CancellationToken cancellationToken)
    {
        _logger.LogInformation("\n=== 测试双向流式 RPC（发送 3 条消息）===");
        await foreach (var response in _client.Chat(GenerateMessages()))
        {
            _logger.LogInformation(
                "[{Timestamp:HH:mm:ss}] {UserName}: {Content}",
                response.Timestamp,
                response.UserName,
                response.Content);
        }
    }

    /// <summary>
    /// 停止服务时执行
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("gRPC 客户端停止");
        return Task.CompletedTask;
    }
}
