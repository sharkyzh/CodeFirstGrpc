# Draft: .NET 10 gRPC Code-First 项目

## 项目需求

### 核心目标
创建一个完整的 .NET 10 gRPC Code-First 示例项目，演示 protobuf-net.Grpc 的所有核心功能。

### 项目结构
1. **GrpcCodeFirst.Server** - gRPC 服务器项目
2. **GrpcCodeFirst.Client** - gRPC 客户端项目
3. **GrpcCodeFirst.Tests** - 单元测试和集成测试项目

### 功能范围

#### 服务器功能 (GrpcCodeFirst.Server)
- [ ] 一元 RPC (Unary RPC) - SayHello
- [ ] 服务器流式 RPC (Server Streaming) - GetTimeSeries
- [ ] 客户端流式 RPC (Client Streaming) - UploadNumbers
- [ ] 双向流式 RPC (Bidirectional Streaming) - Chat
- [ ] 依赖注入示例（使用 ILogger、自定义服务）
- [ ] gRPC 反射服务（用于 Postman 调试）
- [ ] 完整的错误处理和日志记录
- [ ] HTTPS/TLS 支持

#### 客户端功能 (GrpcCodeFirst.Client)
- [ ] 连接到服务器的通道管理
- [ ] 一元 RPC 调用示例
- [ ] 服务器流式消费示例
- [ ] 客户端流式发送示例
- [ ] 双向流式通信示例
- [ ] 错误处理和重试逻辑
- [ ] 配置化管理

#### 测试项目 (GrpcCodeFirst.Tests)
- [ ] xUnit 测试框架
- [ ] 服务接口的单元测试（使用 Mock）
- [ ] gRPC 集成测试（实际启动服务器）
- [ ] 流式 RPC 测试
- [ ] 覆盖率报告

### 技术栈
- .NET 10 SDK
- **.slnx XML 格式解决方案文件** (.NET 10 新特性)
- protobuf-net.Grpc.AspNetCore
- protobuf-net.Grpc.ClientFactory
- xUnit + Moq
- Microsoft.Extensions.Logging
- .NET 10 SDK
- protobuf-net.Grpc.AspNetCore
- protobuf-net.Grpc.ClientFactory
- xUnit + Moq
- Microsoft.Extensions.Logging

### 文档要求
- [ ] 详细的 README.md（项目说明、运行步骤、API 文档）
- [ ] 代码注释（XML 文档注释）
- [ ] 架构说明文档

### 最佳实践
- [ ] 遵循 SOLID 原则
- [ ] 使用异步/await 模式
- [ ] 可空引用类型启用
- [ ] 依赖注入最佳实践
- [ ] 异常处理策略

### 排除项
- 不使用 Proto-First 方式（.proto 文件）
- 不实现认证/授权（保持示例简洁）
- 不包含 Docker 支持（用户未要求）
- 不包含负载均衡（超出示例范围）

## 补充问题（待确认）

### 可选增强项
1. **是否包含 Docker 支持？** - 便于容器化部署
2. **是否包含健康检查？** - gRPC 健康检查服务
3. **是否包含中间件示例？** - 日志、指标、超时等
4. **是否包含 OpenAPI/Swagger？** - 用于 HTTP/REST 转换
5. **是否包含性能基准测试？** - BenchmarkDotNet
6. **是否需要配置热重载？** - 运行时配置更新

---

## 工作计划已生成

**计划文件位置**: `.sisyphus/plans/grpc-codefirst-net10.md`

**生成时间**: 2026-03-12

**任务总数**: 20 个主要任务 + 4 个最终验证任务

**预计波浪数**: 4 个波浪

**并行度**: 高度并行（Wave 2 和 Wave 3 有多个任务可并行执行）


---

## 更新记录

### 2026-03-12 - 添加所有增强型功能
用户确认添加以下所有增强型功能：
1. ✅ Docker 支持
2. ✅ 健康检查服务
3. ✅ 中间件示例
4. ✅ OpenAPI/Swagger 支持
5. ✅ 性能基准测试
6. ✅ 配置热重载
7. ✅ 认证/授权 (JWT)
8. ✅ gRPC 拦截器
9. ✅ 结构化日志 (Serilog)

**更新后任务总数**: 29 个主要任务 + 4 个最终验证任务
**更新后波浪数**: 5 个波浪

