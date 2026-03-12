using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 服务器流式响应消息，用于定期发送时间戳和计数。
/// </summary>
[ProtoContract]
public record TimeTick
{
    /// <summary>
    /// 消息生成的时间戳。
    /// </summary>
    [ProtoMember(1)]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// 当前的计数值。
    /// </summary>
    [ProtoMember(2)]
    public int TickNumber { get; init; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public TimeTick() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public TimeTick(DateTime timestamp, int tickNumber)
    {
        Timestamp = timestamp;
        TickNumber = tickNumber;
    }
}
