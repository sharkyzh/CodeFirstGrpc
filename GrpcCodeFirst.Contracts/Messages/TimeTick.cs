using ProtoBuf;
using System;

namespace GrpcCodeFirst.Contracts.Messages;

/// <summary>
/// 服务器流式响应消息，用于定期发送时间戳和计数。
/// </summary>
/// <param name="Timestamp">消息生成的时间戳。</param>
/// <param name="TickNumber">当前的计数值。</param>
[ProtoContract]
public record TimeTick(
    [property: ProtoMember(1)] DateTime Timestamp,
    [property: ProtoMember(2)] int TickNumber);
