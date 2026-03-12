using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 双向流式聊天消息，用于实时聊天服务。
/// </summary>
/// <param name="UserName">发送消息的用户名。</param>
/// <param name="Content">消息内容。</param>
/// <param name="Timestamp">消息发送的时间戳。</param>
[ProtoContract]
public record ChatMessage(
    [property: ProtoMember(1)] string UserName,
    [property: ProtoMember(2)] string Content,
    [property: ProtoMember(3)] DateTime Timestamp);
