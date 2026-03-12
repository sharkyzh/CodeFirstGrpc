using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 客户端流式响应消息，包含累加结果和计数。
/// </summary>
[ProtoContract]
public record SumResult
{
    /// <summary>
    /// 所有接收到的数值的总和。
    /// </summary>
    [ProtoMember(1)]
    public int Sum { get; init; }

    /// <summary>
    /// 接收到的数值个数。
    /// </summary>
    [ProtoMember(2)]
    public int Count { get; init; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public SumResult() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SumResult(int sum, int count)
    {
        Sum = sum;
        Count = count;
    }
}
