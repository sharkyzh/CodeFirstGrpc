using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 客户端流式响应消息，包含累加结果和计数。
/// </summary>
/// <param name="Sum">所有接收到的数值的总和。</param>
/// <param name="Count">接收到的数值个数。</param>
[ProtoContract]
public record SumResult(
    [property: ProtoMember(1)] int Sum,
    [property: ProtoMember(2)] int Count);
