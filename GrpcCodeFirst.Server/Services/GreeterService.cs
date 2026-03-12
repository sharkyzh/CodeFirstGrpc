using System.Runtime.CompilerServices;
using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using ProtoBuf.Grpc;

namespace GrpcCodeFirst.Server.Services;

/// <summary>
/// gRPC 问候服务实现
/// </summary>
public class GreeterService : IGreeterService
{
    private readonly ILogger<GreeterService> _logger;

    /// <summary>
    /// 初始化 GreeterService 的新实例
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public GreeterService(ILogger<GreeterService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public ValueTask<HelloReply> SayHello(HelloRequest request, CallContext context = default)
    {
        _logger.LogInformation("收到来自 {Name} 的问候请求", request.Name);
        return ValueTask.FromResult(new HelloReply
        {
            Message = $"你好, {request.Name}! 现在是 {DateTime.Now:HH:mm:ss}"
        });
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default)
    {
        _logger.LogInformation("开始服务器时间流");
        var cancellationToken = context.CancellationToken;
        
        try
        {
            for (int i = 0; i < 60; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return new TimeTick(DateTime.Now, i + 1);
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            }
        }
        finally
        {
            _logger.LogInformation("服务器时间流已结束");
        }
    }

    /// <inheritdoc />
    public async ValueTask<SumResult> SumNumbers(IAsyncEnumerable<NumberSequence> numbers, CallContext context = default)
    {
        _logger.LogInformation("开始接收数字流");
        var cancellationToken = context.CancellationToken;
        
        int sum = 0;
        int count = 0;
        
        await foreach (var number in numbers.WithCancellation(cancellationToken))
        {
            sum += number.Value;
            count++;
            _logger.LogDebug("收到数字: {Value}, 当前总和: {Sum}", number.Value, sum);
        }
        
        _logger.LogInformation("数字流接收完成，共 {Count} 个数字，总和 {Sum}", count, sum);
        
        return new SumResult(sum, count);
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<ChatMessage> Chat(IAsyncEnumerable<ChatMessage> messages, CallContext context = default)
    {
        _logger.LogInformation("开始聊天会话");
        var cancellationToken = context.CancellationToken;
        
        await foreach (var message in messages.WithCancellation(cancellationToken))
        {
            _logger.LogInformation("收到来自 {User} 的消息: {Content}", 
                message.UserName, message.Content);
            
            yield return new ChatMessage(
                "Server",
                $"收到你的消息: '{message.Content}'",
                DateTime.Now
            );
        }
        
        _logger.LogInformation("聊天会话已结束");
    }
}
