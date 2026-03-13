using Microsoft.AspNetCore.Authorization;

using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using ProtoBuf.Grpc;
using Serilog.Context;

namespace GrpcCodeFirst.Server.Services;

/// <summary>
/// gRPC 问候服务实现
/// </summary>
[Authorize]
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
        // 使用 PushProperty 添加 CorrelationId 到日志上下文
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("Method", "SayHello"))
        using (LogContext.PushProperty("UserName", request.Name))
        {
            _logger.LogInformation(
                "收到问候请求: {UserName}, CorrelationId: {CorrelationId}",
                request.Name, correlationId);

            return ValueTask.FromResult(new HelloReply
            {
                Message = $"你好, {request.Name}! 现在是 {DateTime.Now:HH:mm:ss}"
            });
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default)
    {
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("Method", "StreamServerTime"))
        {
            _logger.LogInformation(
                "开始服务器时间流, CorrelationId: {CorrelationId}",
                correlationId);

            var cancellationToken = context.CancellationToken;

            try
            {
                for (int i = 0; i < 60; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    using (LogContext.PushProperty("TickNumber", i + 1))
                    {
                        _logger.LogDebug(
                            "发送时间戳 #{TickNumber}, CorrelationId: {CorrelationId}",
                            i + 1, correlationId);
                    }

                    yield return new TimeTick(DateTime.Now, i + 1);
                    await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
                }
            }
            finally
            {
                _logger.LogInformation(
                    "服务器时间流已结束, 共发送 {TickCount} 个时间戳, CorrelationId: {CorrelationId}",
                    60, correlationId);
            }
        }
    }

    /// <inheritdoc />
    public async ValueTask<SumResult> SumNumbers(IAsyncEnumerable<NumberSequence> numbers, CallContext context = default)
    {
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("Method", "SumNumbers"))
        {
            _logger.LogInformation(
                "开始接收数字流, CorrelationId: {CorrelationId}",
                correlationId);

            var cancellationToken = context.CancellationToken;

            int sum = 0;
            int count = 0;

            await foreach (var number in numbers.WithCancellation(cancellationToken))
            {
                sum += number.Value;
                count++;

                using (LogContext.PushProperty("CurrentValue", number.Value))
                using (LogContext.PushProperty("RunningSum", sum))
                using (LogContext.PushProperty("Count", count))
                {
                    _logger.LogDebug(
                        "收到数字: {CurrentValue}, 当前总和: {RunningSum}, 计数: {Count}, CorrelationId: {CorrelationId}",
                        number.Value, sum, count, correlationId);
                }
            }

            _logger.LogInformation(
                "数字流接收完成，共 {Count} 个数字，总和 {Sum}, CorrelationId: {CorrelationId}",
                count, sum, correlationId);

            return new SumResult(sum, count);
        }
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<ChatMessage> Chat(IAsyncEnumerable<ChatMessage> messages, CallContext context = default)
    {
        var correlationId = Guid.NewGuid().ToString("N")[..8];
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("Method", "Chat"))
        {
            _logger.LogInformation(
                "开始聊天会话, CorrelationId: {CorrelationId}",
                correlationId);

            var cancellationToken = context.CancellationToken;
            int messageCount = 0;

            await foreach (var message in messages.WithCancellation(cancellationToken))
            {
                messageCount++;

                using (LogContext.PushProperty("UserName", message.UserName))
                using (LogContext.PushProperty("MessageCount", messageCount))
                {
                    _logger.LogInformation(
                        "收到来自 {UserName} 的消息 #{MessageCount}: {Content}, CorrelationId: {CorrelationId}",
                        message.UserName, messageCount, message.Content, correlationId);
                }

                yield return new ChatMessage(
                    "Server",
                    $"收到你的消息: '{message.Content}'",
                    DateTime.Now
                );
            }

            _logger.LogInformation(
                "聊天会话已结束, 共处理 {MessageCount} 条消息, CorrelationId: {CorrelationId}",
                messageCount, correlationId);
        }
    }
}
