using GrpcCodeFirst.Contracts.Messages;
using GrpcCodeFirst.Server.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace GrpcCodeFirst.Tests.Unit;

/// <summary>
/// GreeterService 单元测试
/// </summary>
public class GreeterServiceTests
{
    private readonly Mock<ILogger<GreeterService>> _loggerMock;
    private readonly GreeterService _service;

    /// <summary>
    /// 初始化测试
    /// </summary>
    public GreeterServiceTests()
    {
        _loggerMock = new Mock<ILogger<GreeterService>>();
        _service = new GreeterService(_loggerMock.Object);
    }

    /// <summary>
    /// 测试 SayHello 返回正确消息
    /// </summary>
    [Fact]
    public async Task SayHello_ReturnsCorrectMessage()
    {
        // Arrange
        var request = new HelloRequest { Name = "Test" };

        // Act
        var result = await _service.SayHello(request);

        // Assert
        Assert.Contains("Test", result.Message);
        Assert.Contains("你好", result.Message);
    }

    /// <summary>
    /// 测试 SumNumbers 计算正确总和
    /// </summary>
    [Fact]
    public async Task SumNumbers_ReturnsCorrectSum()
    {
        // Arrange
        async IAsyncEnumerable<NumberSequence> GenerateNumbers()
        {
            yield return new NumberSequence(1);
            yield return new NumberSequence(2);
            yield return new NumberSequence(3);
        }

        // Act
        var result = await _service.SumNumbers(GenerateNumbers());

        // Assert
        Assert.Equal(6, result.Sum);
        Assert.Equal(3, result.Count);
    }

    /// <summary>
    /// 测试 SumNumbers 处理空流返回零
    /// </summary>
    [Fact]
    public async Task SumNumbers_WithEmptyStream_ReturnsZero()
    {
        // Arrange
        async IAsyncEnumerable<NumberSequence> GenerateEmpty()
        {
            await Task.CompletedTask;
            yield break;
        }

        // Act
        var result = await _service.SumNumbers(GenerateEmpty());

        // Assert
        Assert.Equal(0, result.Sum);
        Assert.Equal(0, result.Count);
    }
}
