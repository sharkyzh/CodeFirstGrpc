using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 客户端流式请求消息，用于发送数字序列进行累加。
/// </summary>
/// <param name="Value">要累加的数值。</param>
[ProtoContract]
public record NumberSequence(
    [property: ProtoMember(1)] int Value);
