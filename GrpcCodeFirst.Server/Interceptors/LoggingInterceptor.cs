using Grpc.Core;
using Grpc.Core.Interceptors;

namespace GrpcCodeFirst.Server.Interceptors;

/// <summary>
/// gRPC 日志拦截器
/// </summary>
public class LoggingInterceptor : Interceptor
{
    private readonly ILogger<LoggingInterceptor> _logger;

    /// <summary>
    /// 初始化 LoggingInterceptor 的新实例
    /// </summary>
    /// <param name="logger">日志记录器</param>
    public LoggingInterceptor(ILogger<LoggingInterceptor> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 处理一元服务器请求
    /// </summary>
    /// <typeparam name="TRequest">请求类型</typeparam>
    /// <typeparam name="TResponse">响应类型</typeparam>
    /// <param name="request">请求对象</param>
    /// <param name="context">服务器调用上下文</param>
    /// <param name="continuation">后续处理方法</param>
    /// <returns>响应对象</returns>
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        _logger.LogInformation("开始处理请求: {Method}", context.Method);
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var response = await continuation(request, context);
            stopwatch.Stop();
            _logger.LogInformation("请求 {Method} 完成，耗时 {ElapsedMs}ms",
                context.Method, stopwatch.ElapsedMilliseconds);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "请求 {Method} 失败", context.Method);
            throw;
        }
    }
}
