namespace GrpcCodeFirst.Server.Configuration;

/// <summary>
/// gRPC 配置选项
/// </summary>
public class GrpcOptions
{
    /// <summary>
    /// 最大接收消息大小（字节），默认 4MB
    /// </summary>
    public int MaxReceiveMessageSize { get; set; } = 4194304;

    /// <summary>
    /// 是否启用详细错误信息
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = true;
}
