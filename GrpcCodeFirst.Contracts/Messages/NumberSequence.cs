using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 客户端流式请求消息，用于发送数字序列进行累加。
/// </summary>
[ProtoContract]
public record NumberSequence
{
    /// <summary>
    /// 要累加的数值。
    /// </summary>
    [ProtoMember(1)]
    public int Value { get; init; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public NumberSequence() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public NumberSequence(int value)
    {
        Value = value;
    }
}
