using GrpcCodeFirst.Contracts.Interfaces;
using GrpcCodeFirst.Contracts.Messages;
using ProtoBuf.Grpc.Client;

namespace GrpcCodeFirst.Tests.Integration;

/// <summary>
/// GreeterService 集成测试
/// </summary>
public class GreeterServiceIntegrationTests : IClassFixture<GrpcServerFixture>
{
    private readonly GrpcServerFixture _fixture;
    private readonly IGreeterService _client;

    /// <summary>
    /// 初始化集成测试
    /// </summary>
    public GreeterServiceIntegrationTests(GrpcServerFixture fixture)
    {
        _fixture = fixture;
        _client = _fixture.Channel.CreateGrpcService<IGreeterService>();
    }

    /// <summary>
    /// 测试 SayHello 返回正确消息
    /// </summary>
    [Fact]
    public async Task SayHello_ReturnsCorrectMessage()
    {
        // Arrange
        var request = new HelloRequest { Name = "IntegrationTest" };

        // Act
        var result = await _client.SayHello(request);

        // Assert
        Assert.Contains("IntegrationTest", result.Message);
    }

    /// <summary>
    /// 测试 StreamServerTime 返回多个时间戳
    /// </summary>
    [Fact]
    public async Task StreamServerTime_ReturnsMultipleTicks()
    {
        // Arrange
        var ticks = new List<TimeTick>();

        // Act
        await foreach (var tick in _client.StreamServerTime())
        {
            ticks.Add(tick);
            if (ticks.Count >= 3) break;
        }

        // Assert
        Assert.True(ticks.Count >= 3);
        Assert.True(ticks[0].TickNumber > 0);
    }

    /// <summary>
    /// 测试 SumNumbers 计算正确总和
    /// </summary>
    [Fact]
    public async Task SumNumbers_CalculatesCorrectSum()
    {
        // Arrange
        async IAsyncEnumerable<NumberSequence> GenerateNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                yield return new NumberSequence(i);
            }
        }

        // Act
        var result = await _client.SumNumbers(GenerateNumbers());

        // Assert
        Assert.Equal(15, result.Sum); // 1+2+3+4+5
        Assert.Equal(5, result.Count);
    }

    /// <summary>
    /// 测试 Chat 回显消息
    /// </summary>
    [Fact]
    public async Task Chat_EchoesMessages()
    {
        // Arrange
        var messages = new[] { "Hello", "World", "Test" };
        async IAsyncEnumerable<ChatMessage> GenerateMessages()
        {
            foreach (var msg in messages)
            {
                yield return new ChatMessage("TestClient", msg, DateTime.Now);
            }
        }

        // Act
        var responses = new List<ChatMessage>();
        await foreach (var response in _client.Chat(GenerateMessages()))
        {
            responses.Add(response);
        }

        // Assert
        Assert.Equal(3, responses.Count);
        Assert.All(responses, r => Assert.Equal("Server", r.UserName));
    }
}
