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
    [OperationContract]
    ValueTask<HelloReply> SayHello(HelloRequest request, CallContext context = default);
    
    /// <summary>
    /// 服务器流式 RPC：推送服务器时间
    /// </summary>
    [OperationContract]
    IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default);
    
    /// <summary>
    /// 客户端流式 RPC：计算数字总和
    /// </summary>
    [OperationContract]
    ValueTask<SumResult> SumNumbers(IAsyncEnumerable<NumberSequence> numbers, CallContext context = default);
    
    /// <summary>
    /// 双向流式 RPC：聊天
    /// </summary>
    [OperationContract]
    IAsyncEnumerable<ChatMessage> Chat(IAsyncEnumerable<ChatMessage> messages, CallContext context = default);
}
