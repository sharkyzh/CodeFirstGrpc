using System.ServiceModel;
using System.Threading.Tasks;
using GrpcCodeFirst.Contracts.Messages;
using ProtoBuf.Grpc;

namespace GrpcCodeFirst.Contracts.Interfaces;

/// <summary>
/// gRPC 问候服务接口 - Code-First 方式
/// </summary>
[ServiceContract]
public interface IGreeterService
{
    /// <summary>
    /// 一元 RPC：发送问候
    /// </summary>
    /// <param name="request">问候请求，包含客户端提供的名称</param>
    /// <param name="context">gRPC 调用上下文</param>
    /// <returns>包含问候消息的响应</returns>
    [OperationContract]
    ValueTask<HelloReply> SayHello(HelloRequest request, CallContext context = default);

    /// <summary>
    /// 服务器流式 RPC：推送服务器时间
    /// </summary>
    /// <param name="context">gRPC 调用上下文</param>
    /// <returns>服务器时间滴答流</returns>
    [OperationContract]
    IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default);

    /// <summary>
    /// 客户端流式 RPC：计算数字总和
    /// </summary>
    /// <param name="numbers">客户端发送的数字序列流</param>
    /// <param name="context">gRPC 调用上下文</param>
    /// <returns>包含总和的响应</returns>
    [OperationContract]
    ValueTask<SumResult> SumNumbers(IAsyncEnumerable<NumberSequence> numbers, CallContext context = default);

    /// <summary>
    /// 双向流式 RPC：聊天
    /// </summary>
    /// <param name="messages">客户端发送的消息流</param>
    /// <param name="context">gRPC 调用上下文</param>
    /// <returns>服务器响应的消息流</returns>
    [OperationContract]
    IAsyncEnumerable<ChatMessage> Chat(IAsyncEnumerable<ChatMessage> messages, CallContext context = default);
}
