using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 双向流式聊天消息，用于实时聊天服务。
/// </summary>
[ProtoContract]
public record ChatMessage
{
    /// <summary>
    /// 发送消息的用户名。
    /// </summary>
    [ProtoMember(1)]
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// 消息内容。
    /// </summary>
    [ProtoMember(2)]
    public string Content { get; init; } = string.Empty;

    /// <summary>
    /// 消息发送的时间戳。
    /// </summary>
    [ProtoMember(3)]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public ChatMessage() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public ChatMessage(string userName, string content, DateTime timestamp)
    {
        UserName = userName;
        Content = content;
        Timestamp = timestamp;
    }
}
