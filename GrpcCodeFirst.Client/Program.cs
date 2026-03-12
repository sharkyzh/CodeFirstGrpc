using Grpc.Net.Client;
using GrpcCodeFirst.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProtoBuf.Grpc.Client;

namespace GrpcCodeFirst.Client;

/// <summary>
/// 客户端应用程序入口点
/// </summary>
class Program
{
    /// <summary>
    /// 应用程序主入口方法
    /// </summary>
    /// <param name="args">命令行参数</param>
    static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // 配置 gRPC 通道
        builder.Services.AddSingleton<GrpcChannel>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var serverUrl = configuration["Grpc:ServerUrl"] ?? "https://localhost:5001";

            return GrpcChannel.ForAddress(serverUrl, new GrpcChannelOptions
            {
                HttpHandler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
                }
            });
        });

        // 注册 gRPC 客户端
        builder.Services.AddScoped<IGreeterService>(provider =>
        {
            var channel = provider.GetRequiredService<GrpcChannel>();
            return GrpcClientFactory.CreateGrpcService<IGreeterService>(channel);
        });

        // 添加托管服务
        builder.Services.AddHostedService<GrpcClientWorker>();

        var host = builder.Build();
        host.Run();
    }
}
