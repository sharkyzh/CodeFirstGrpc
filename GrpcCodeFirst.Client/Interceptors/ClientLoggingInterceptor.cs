using Grpc.Core;
using Grpc.Core.Interceptors;

namespace GrpcCodeFirst.Client.Interceptors;

/// <summary>
/// 客户端日志拦截器
/// </summary>
public class ClientLoggingInterceptor : Interceptor
{
    /// <summary>
    /// 异步一元调用
    /// </summary>
    public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation)
    {
        Console.WriteLine($"[Client] Sending request to {context.Method.Name}");
        return continuation(request, context);
    }

    /// <summary>
    /// 服务端流式调用
    /// </summary>
    public override AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation)
    {
        Console.WriteLine($"[Client] Starting server streaming: {context.Method.Name}");
        return continuation(request, context);
    }

    /// <summary>
    /// 客户端流式调用
    /// </summary>
    public override AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation)
    {
        Console.WriteLine($"[Client] Starting client streaming: {context.Method.Name}");
        return continuation(context);
    }

    /// <summary>
    /// 双向流式调用
    /// </summary>
    public override AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation)
    {
        Console.WriteLine($"[Client] Starting duplex streaming: {context.Method.Name}");
        return continuation(context);
    }
}
