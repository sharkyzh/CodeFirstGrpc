using ProtoBuf;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 一元 RPC 请求消息，用于简单的问候服务。
/// </summary>
[ProtoContract]
public record HelloRequest
{
    /// <summary>
    /// 客户端提供的名称，用于生成问候消息。
    /// </summary>
    [ProtoMember(1)]
    public string Name { get; init; } = string.Empty;
}
