using ProtoBuf;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 一元 RPC 响应消息，包含服务器生成的问候语。
/// </summary>
[ProtoContract]
public record HelloReply
{
    /// <summary>
    /// 服务器生成的问候消息。
    /// </summary>
    [ProtoMember(1)]
    public string Message { get; init; } = string.Empty;
}
