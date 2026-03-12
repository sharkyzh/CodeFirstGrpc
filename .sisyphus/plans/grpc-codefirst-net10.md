# .NET 10 gRPC Code-First 完整示例项目

## TL;DR

> **快速摘要**：创建一个完整的 .NET 10 gRPC Code-First 示例项目，包含服务器、客户端和测试三个项目，演示所有四种 RPC 模式（一元、服务器流式、客户端流式、双向流式），以及依赖注入、反射服务、单元测试和集成测试。
> 
> **交付物**：
> - GrpcCodeFirst.Server - gRPC 服务器项目
> - GrpcCodeFirst.Client - gRPC 客户端项目
> - GrpcCodeFirst.Tests - 测试项目（单元测试 + 集成测试）
> - README.md - 详细文档
> 
> **预计工作量**：中等
> **并行执行**：是（3 个波浪）
> **关键路径**：项目创建 → 共享契约 → 服务器实现 → 客户端实现 → 测试 → 验证

---

## Context

### 原始需求
用户希望基于文章中的 Code-First gRPC 概念，创建一个完整的 .NET 10 测试项目，包含：
1. 服务器与客户端两个项目
2. 完整功能示例（一元 RPC + 三种流式 RPC）
3. 依赖注入示例
4. 反射服务支持
5. 独立的 xUnit 测试项目
6. 详细的 README 和代码注释

### 需求澄清
**已确认**：
- ✅ 完整方案（服务器 + 客户端）
- ✅ 所有四种 RPC 模式
- ✅ 依赖注入
- ✅ 反射服务
- ✅ xUnit 单元测试 + 集成测试
- ✅ 详细文档

**可选增强项（待确认）**：
1. Docker 支持
2. 健康检查服务
3. 中间件示例
4. OpenAPI/Swagger
5. 性能基准测试
6. 配置热重载

---

## Work Objectives

### 核心目标
构建一个生产级别的 .NET 10 gRPC Code-First 示例项目，展示 protobuf-net.Grpc 的完整功能集和最佳实践。

### 具体交付物
1. **GrpcCodeFirst.Server**
   - ASP.NET Core gRPC 服务器
   - 4 个 RPC 服务方法
   - 依赖注入配置
   - 反射服务
   - 日志和错误处理

2. **GrpcCodeFirst.Client**
   - 控制台应用程序
   - 服务调用示例
   - 流式处理示例
   - 错误处理
   - 配置文件

3. **GrpcCodeFirst.Tests**
   - xUnit 测试项目
   - 单元测试（Mock）
   - 集成测试（真实服务器）
   - 流式测试
   - 覆盖率配置

4. **文档**
   - 根目录 README.md
   - 项目内代码注释（XML 文档）
   - 架构说明

### 定义完成标准
- [x] 所有项目可编译通过（`dotnet build` 无错误）
- [x] 单元测试全部通过（`dotnet test` 100% 通过）
- [ ] 集成测试验证所有 RPC 模式
- [ ] 服务器启动成功并响应请求
- [ ] 客户端成功调用所有服务方法
- [x] README 文档完整清晰

### 必须包含
- 一元 RPC (SayHello)
- 服务器流式 RPC (StreamServerTime)
- 客户端流式 RPC (SumNumbers)
- 双向流式 RPC (Chat)
- 依赖注入（ILogger、自定义服务）
- gRPC 反射服务
- 完整的 XML 文档注释
- 错误处理

### 明确排除（边界）
- 不使用 Proto-First 方式
- 不实现认证/授权（保持示例简洁）
- 不包含负载均衡
- 不包含 Kubernetes 部署

---

## Verification Strategy

### 测试策略决策
- **基础设施存在**：否（需要创建）
- **自动化测试**：是（xUnit）
- **框架**：xUnit + Moq + Microsoft.AspNetCore.TestHost
- **策略**：测试优先（先写测试后实现）

### QA 策略
每个任务必须包含代理可执行的 QA 场景：
- **构建验证**：`dotnet build` 成功
- **单元测试**：`dotnet test --filter Category=Unit` 通过
- **集成测试**：`dotnet test --filter Category=Integration` 通过
- **端到端**：客户端成功调用服务器

---

## Execution Strategy

### 并行执行波浪

```
Wave 1 (基础架构 - 可同时执行):
├── T1: 创建解决方案和项目结构 [quick]
├── T2: 创建共享契约项目 [quick]
├── T3: 配置 NuGet 包引用 [quick]
└── T4: 创建 .editorconfig 和 EditorConfig [quick]

Wave 2 (核心实现 - 依赖 Wave 1):
├── T5: 实现共享消息契约 [quick]
├── T6: 实现服务接口契约 [quick]
├── T7: 实现服务器一元 RPC [unspecified-high]
├── T8: 实现服务器流式 RPC [unspecified-high]
├── T9: 实现客户端流式 RPC [unspecified-high]
├── T10: 实现双向流式 RPC [unspecified-high]
└── T11: 配置服务器依赖注入和反射 [unspecified-high]

Wave 3 (客户端与测试 - 依赖 Wave 2):
├── T12: 实现客户端一元调用 [unspecified-high]
├── T13: 实现客户端流式调用 [unspecified-high]
├── T14: 配置客户端通道工厂 [unspecified-high]
├── T15: 编写单元测试 [deep]
├── T16: 编写集成测试 [deep]
└── T17: 编写 README 文档 [writing]

Wave 4 (验证与完善):
├── T18: 运行所有测试并修复问题 [unspecified-high]
├── T19: 代码审查和质量检查 [unspecified-high]
└── T20: 端到端验证 [unspecified-high]

Wave 5 (增强功能 - 依赖 Wave 4，可并行):
├── T21: 添加 Docker 支持 [unspecified-high]
├── T22: 实现 gRPC 健康检查服务 [unspecified-high]
├── T23: 添加中间件示例 [unspecified-high]
├── T24: 添加 OpenAPI/Swagger 支持 [unspecified-high]
├── T25: 添加性能基准测试 [unspecified-high]
├── T26: 实现配置热重载 [unspecified-high]
├── T27: 添加认证/授权示例 (JWT) [unspecified-high]
├── T28: 添加 gRPC 拦截器示例 [unspecified-high]
└── T29: 添加结构化日志 (Serilog) [unspecified-high]

关键路径：T1 → T2 → T5 → T6 → T7 → T8 → T9 → T10 → T15 → T18 → T20 → F1-F4
并行加速：约 70% 比串行快
```
Wave 1 (基础架构 - 可同时执行):
├── T1: 创建解决方案和项目结构 [quick]
├── T2: 创建共享契约项目 [quick]
├── T3: 配置 NuGet 包引用 [quick]
└── T4: 创建 .editorconfig 和 EditorConfig [quick]

Wave 2 (核心实现 - 依赖 Wave 1):
├── T5: 实现共享消息契约 [quick]
├── T6: 实现服务接口契约 [quick]
├── T7: 实现服务器一元 RPC [unspecified-high]
├── T8: 实现服务器流式 RPC [unspecified-high]
├── T9: 实现客户端流式 RPC [unspecified-high]
├── T10: 实现双向流式 RPC [unspecified-high]
└── T11: 配置服务器依赖注入和反射 [unspecified-high]

Wave 3 (客户端与测试 - 依赖 Wave 2):
├── T12: 实现客户端一元调用 [unspecified-high]
├── T13: 实现客户端流式调用 [unspecified-high]
├── T14: 配置客户端通道工厂 [unspecified-high]
├── T15: 编写单元测试 [deep]
├── T16: 编写集成测试 [deep]
└── T17: 编写 README 文档 [writing]

Wave 4 (验证与完善):
├── T18: 运行所有测试并修复问题 [unspecified-high]
├── T19: 代码审查和质量检查 [unspecified-high]
└── T20: 端到端验证 [unspecified-high]

关键路径：T1 → T2 → T5 → T6 → T7 → T8 → T9 → T10 → T15 → T18 → F1-F4
并行加速：约 60% 比串行快
```

### Agent 分配摘要

- **Wave 1**: 4 个任务 → `quick` x 4
- **Wave 2**: 7 个任务 → `unspecified-high` x 5, `quick` x 2
- **Wave 3**: 6 个任务 → `unspecified-high` x 4, `deep` x 2, `writing` x 1
- **Wave 4**: 3 个任务 → `unspecified-high` x 3
- **Wave 5**: 9 个任务 → `unspecified-high` x 9

> **更新说明**：已添加 Wave 5 包含所有 9 个增强型功能任务（T21-T29）
- **Wave 2**: 7 个任务 → `unspecified-high` x 5, `quick` x 2
- **Wave 3**: 6 个任务 → `unspecified-high` x 4, `deep` x 2, `writing` x 1
- **Wave 4**: 3 个任务 → `unspecified-high` x 3

---

## TODOs

### Wave 1: 基础架构
### Wave 1: 基础架构

> **⚠️ Git 工作流要求（强制执行）**：
> 
> 每个任务完成后**必须**执行以下 Git 流程：
> ```bash
> # 1. 查看变更
> git status
> git diff
> 
> # 2. 添加文件到暂存区
> git add .
> 
> # 3. 创建提交（使用每个任务提供的提交消息）
> git commit -m "type(scope): description"
> 
> # 4. 推送到远程仓库
> git push origin main
> 
> # 5. 验证提交成功
> git log --oneline -1
> ```
> 
> **提交规范**：遵循 Conventional Commits 规范
> - `chore`: 构建/工具/配置变更
> - `feat`: 新功能
> - `fix`: 修复
> - `test`: 测试
> - `docs`: 文档
> - `style`: 代码格式
> - `refactor`: 重构
> - `perf`: 性能优化
> 
> **⚠️ 重要**：每个任务必须完成 Git 提交并推送后才能继续下一个任务！


> **⚠️ Git 工作流要求**：每个任务完成后必须提交代码
> 
> 完成标准包含 Git 提交：
> ```bash
> # 1. 查看变更
> git status
> git diff
> 
> # 2. 添加文件到暂存区
> git add .
> 
> # 3. 创建提交（使用提供的提交信息）
> git commit -m "type(scope): description"
> 
> # 4. 推送到远程仓库
> git push origin main
> 
> # 5. 验证提交
> git log --oneline -3
> ```
> 
> **提交规范**：遵循 Conventional Commits 规范
> - `chore`: 构建/工具变更
> - `feat`: 新功能
> - `fix`: 修复
> - `test`: 测试
> - `docs`: 文档
> - `style`: 代码格式
> - `refactor`: 重构
> 
> **⚠️ 重要**：每个任务必须完成提交后才能继续下一个任务！

- [x] **1. 创建解决方案和项目结构**

  **What to do**:
  创建 .NET 10 解决方案和三个项目：
  1. GrpcCodeFirst.Server (ASP.NET Core gRPC 服务器)
  2. GrpcCodeFirst.Client (控制台应用程序)
  3. GrpcCodeFirst.Tests (xUnit 测试项目)
  4. GrpcCodeFirst.Contracts (共享契约，可选)

  **Must NOT do**:
  - 不要添加任何 NuGet 包（在 T3 中处理）
  - 不要编写任何业务代码

  **Recommended Agent Profile**:
  - **Category**: `quick`
  - **Skills**: []
  - **Rationale**: 纯项目脚手架，无复杂逻辑

  **Parallelization**:
  - **Can Run In Parallel**: NO（必须先创建解决方案）
  - **Blocks**: T2, T3, T4, T5, T6

  **Acceptance Criteria**:
  ```bash
  dotnet --version  # 确认 .NET 10 SDK 已安装
  # 使用 .NET 10 新的 .slnx XML 格式解决方案文件
  dotnet new slnx -n GrpcCodeFirst
  dotnet new web -n GrpcCodeFirst.Server
  dotnet new console -n GrpcCodeFirst.Client
  dotnet new xunit -n GrpcCodeFirst.Tests
  # 将项目添加到解决方案（使用新的 slnx 命令）
  dotnet slnx add GrpcCodeFirst.Server/GrpcCodeFirst.Server.csproj
  dotnet slnx add GrpcCodeFirst.Client/GrpcCodeFirst.Client.csproj
  dotnet slnx add GrpcCodeFirst.Tests/GrpcCodeFirst.Tests.csproj
  dotnet build  # 应成功
  ```

  **QA Scenarios**:
  - **Scenario**: 验证项目结构
    - Tool: Bash
    - Steps:
      1. `ls -la`
      2. `ls GrpcCodeFirst.Server/` - 确认 Program.cs 存在
      3. `ls GrpcCodeFirst.Client/` - 确认 Program.cs 存在
      4. `ls GrpcCodeFirst.Tests/` - 确认 UnitTest1.cs 存在
    - Expected: 所有目录和文件存在
    - Evidence: .sisyphus/evidence/task-1-structure.txt

  **Commit**: YES
  - Message: "chore: 创建解决方案和项目结构"
  - Files: 所有 .csproj, .slnx (使用 .NET 10 新的 XML 格式解决方案文件)
  - Message: "chore: 创建解决方案和项目结构"
  - Files: 所有 .csproj, .slnx (使用 .NET 10 新的 XML 格式解决方案文件)

---

- [x] **2. 创建共享契约项目（可选但推荐）**

  **What to do**:
  创建 GrpcCodeFirst.Contracts 类库项目，存放服务接口和消息类型，供服务器和客户端共享。

  **Must NOT do**:
  - 不要在 Contracts 项目中引用 ASP.NET Core 服务器包

  **Recommended Agent Profile**:
  - **Category**: `quick`

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T3, T4 并行)
  - **Blocked By**: T1
  - **Blocks**: T5, T6

  ```bash
  dotnet new classlib -n GrpcCodeFirst.Contracts
  dotnet slnx add GrpcCodeFirst.Contracts/GrpcCodeFirst.Contracts.csproj
  # 在 Server 和 Client 中添加引用
  dotnet add GrpcCodeFirst.Server reference GrpcCodeFirst.Contracts
  dotnet add GrpcCodeFirst.Client reference GrpcCodeFirst.Contracts
  dotnet add GrpcCodeFirst.Tests reference GrpcCodeFirst.Contracts
  dotnet build
  ```
  ```bash
  dotnet new classlib -n GrpcCodeFirst.Contracts
  dotnet slnx add GrpcCodeFirst.Contracts/GrpcCodeFirst.Contracts.csproj
  # 在 Server 和 Client 中添加引用
  dotnet add GrpcCodeFirst.Server reference GrpcCodeFirst.Contracts
  dotnet add GrpcCodeFirst.Client reference GrpcCodeFirst.Contracts
  dotnet add GrpcCodeFirst.Tests reference GrpcCodeFirst.Contracts
  dotnet build
  ```

  **QA Scenarios**:
  - **Scenario**: 验证引用关系
    - Tool: Bash
    - Steps:
      1. `cat GrpcCodeFirst.Server/GrpcCodeFirst.Server.csproj | grep -A 2 "ProjectReference"`
      2. 确认包含 GrpcCodeFirst.Contracts
    - Expected: 引用配置正确
    - Evidence: .sisyphus/evidence/task-2-references.txt

  **Commit**: YES (与 T1 合并或单独)
  - Message: "chore: 添加共享契约项目"

---

- [x] **3. 配置 NuGet 包引用**

  **What to do**:
  为每个项目添加必要的 NuGet 包：

  **Server 项目**:
  - protobuf-net.Grpc.AspNetCore
  - protobuf-net.Grpc.AspNetCore.Reflection
  - System.ServiceModel.Primitives

  **Client 项目**:
  - Grpc.Net.Client
  - protobuf-net.Grpc
  - protobuf-net.Grpc.ClientFactory
  - Microsoft.Extensions.Hosting

  **Tests 项目**:
  - Microsoft.AspNetCore.TestHost
  - Moq
  - FluentAssertions (可选)

  **Contracts 项目**:
  - protobuf-net.Grpc
  - System.ServiceModel.Primitives

  **Recommended Agent Profile**:
  - **Category**: `quick`

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T2, T4 并行)
  - **Blocked By**: T1
  - **Blocks**: T5, T6, T7+

  **Acceptance Criteria**:
  ```bash
  # Server
  dotnet add GrpcCodeFirst.Server package protobuf-net.Grpc.AspNetCore
  dotnet add GrpcCodeFirst.Server package protobuf-net.Grpc.AspNetCore.Reflection
  dotnet add GrpcCodeFirst.Server package System.ServiceModel.Primitives

  # Client
  dotnet add GrpcCodeFirst.Client package Grpc.Net.Client
  dotnet add GrpcCodeFirst.Client package protobuf-net.Grpc
  dotnet add GrpcCodeFirst.Client package protobuf-net.Grpc.ClientFactory
  dotnet add GrpcCodeFirst.Client package Microsoft.Extensions.Hosting

  # Tests
  dotnet add GrpcCodeFirst.Tests package Microsoft.AspNetCore.TestHost
  dotnet add GrpcCodeFirst.Tests package Moq

  # Contracts
  dotnet add GrpcCodeFirst.Contracts package protobuf-net.Grpc
  dotnet add GrpcCodeFirst.Contracts package System.ServiceModel.Primitives

  dotnet restore
  dotnet build
  ```

  **QA Scenarios**:
  - **Scenario**: 验证包安装
    - Tool: Bash
    - Steps:
      1. `cat GrpcCodeFirst.Server/GrpcCodeFirst.Server.csproj | grep "protobuf-net"`
      2. 确认包版本已添加
    - Expected: 所有必需的包存在
    - Evidence: .sisyphus/evidence/task-3-packages.txt

  **Commit**: YES
  - Message: "chore: 添加 NuGet 包引用"

---

- [x] **4. 创建 .editorconfig 和代码分析配置**

  **What to do**:
  创建 .editorconfig 文件配置代码风格，启用可空引用类型，设置 C# 分析规则。

  **Recommended Agent Profile**:
  - **Category**: `quick`

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T2, T3 并行)
  - **Blocked By**: T1

  **Acceptance Criteria**:
  1. 创建根目录 .editorconfig
  2. 在每个 .csproj 中启用可空引用类型：
     ```xml
     <Nullable>enable</Nullable>
     <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
     ```
  3. 添加 XML 文档生成配置

  **QA Scenarios**:
  - **Scenario**: 验证配置
    - Tool: Bash
    - Steps:
      1. `cat .editorconfig | head -20`
      2. `cat GrpcCodeFirst.Server/GrpcCodeFirst.Server.csproj | grep Nullable`
    - Expected: 配置正确
    - Evidence: .sisyphus/evidence/task-4-editorconfig.txt

  **Commit**: YES
  - Message: "chore: 添加代码风格和可空引用类型配置"

---

### Wave 2: 核心实现

- [x] **5. 实现共享消息契约**

  **What to do**:
  在 GrpcCodeFirst.Contracts 项目中创建消息类型，包括：
  1. `HelloRequest` - 一元 RPC 请求
  2. `HelloReply` - 一元 RPC 响应
  3. `TimeTick` - 服务器流式响应
  4. `NumberSequence` - 客户端流式请求
  5. `SumResult` - 客户端流式响应
  6. `ChatMessage` - 双向流式消息
  7. `StatusResponse` - 通用状态响应

  **Must NOT do**:
  - 不要在此项目中实现服务逻辑
  - 不要引用 ASP.NET Core

  **Recommended Agent Profile**:
  - **Category**: `quick`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T6 并行)
  - **Blocked By**: T2, T3
  - **Blocks**: T7-T11

  **Acceptance Criteria**:
  - 所有消息类使用 `[ProtoContract]` 标记
  - 所有字段使用 `[ProtoMember(n)]` 标记（字段编号从 1 开始）
  - 使用 C# 9+ 记录类型或属性
  - 可空引用类型正确配置
  - XML 文档注释完整

  **References**:
  - 文章中 `[ProtoContract]` 和 `[ProtoMember]` 用法
  - protobuf-net.Grpc 文档

  **QA Scenarios**:
  - **Scenario**: 验证消息类型可序列化
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Contracts`
      2. 创建测试文件验证 ProtoBuf 序列化
    - Expected: 编译成功，无警告
    - Evidence: .sisyphus/evidence/task-5-contracts.txt

  **Commit**: YES
  - Message: "feat(contracts): 添加共享消息契约"

---

- [x] **6. 实现服务接口契约**

  **What to do**:
  在 GrpcCodeFirst.Contracts 项目中定义服务接口：
  ```csharp
  [ServiceContract]
  public interface IGreeterService
  {
      // 一元 RPC
      [OperationContract]
      ValueTask<HelloReply> SayHello(HelloRequest request, CallContext context = default);
      
      // 服务器流式 RPC
      [OperationContract]
      IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default);
      
      // 客户端流式 RPC
      [OperationContract]
      ValueTask<SumResult> SumNumbers(IAsyncEnumerable<NumberSequence> numbers, CallContext context = default);
      
      // 双向流式 RPC
      [OperationContract]
      IAsyncEnumerable<ChatMessage> Chat(IAsyncEnumerable<ChatMessage> messages, CallContext context = default);
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `quick`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T5 并行)
  - **Blocked By**: T2, T3
  - **Blocks**: T7-T11

  **Acceptance Criteria**:
  - 接口使用 `[ServiceContract]` 标记
  - 方法使用 `[OperationContract]` 标记
  - 支持 ValueTask（非 Task）以获得更好性能
  - 正确使用 IAsyncEnumerable 表示流式

  **QA Scenarios**:
  - **Scenario**: 验证接口定义
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Contracts`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-6-interface.txt

  **Commit**: YES
  - Message: "feat(contracts): 添加服务接口契约"

---

- [x] **7. 实现服务器一元 RPC 服务**

  **What to do**:
  在 Server 项目中实现 IGreeterService 接口的一元 RPC 方法：
  ```csharp
  public class GreeterService : IGreeterService
  {
      private readonly ILogger<GreeterService> _logger;
      
      public GreeterService(ILogger<GreeterService> logger)
      {
          _logger = logger;
      }
      
      public ValueTask<HelloReply> SayHello(HelloRequest request, CallContext context = default)
      {
          _logger.LogInformation("收到来自 {Name} 的问候请求", request.Name);
          return ValueTask.FromResult(new HelloReply
          {
              Message = $"你好, {request.Name}! 现在是 {DateTime.Now:HH:mm:ss}"
          });
      }
  }
  ```

  **Must NOT do**:
  - 不要实现其他 RPC 方法（在 T8-T10 中）
  - 不要添加认证逻辑

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`, `dotnet-backend-patterns`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T8, T9, T10 并行)
  - **Blocked By**: T5, T6

  **Acceptance Criteria**:
  - 正确实现 IGreeterService 接口
  - 使用构造函数注入 ILogger
  - 方法返回 ValueTask<T>
  - 包含适当的日志记录
  - XML 文档注释完整

  **QA Scenarios**:
  - **Scenario**: 验证服务实现编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Server`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-7-unary.txt

  **Commit**: YES
  - Message: "feat(server): 实现一元 RPC 服务"

---

- [x] **8. 实现服务器流式 RPC 服务**

  **What to do**:
  实现服务器流式 RPC 方法 StreamServerTime：
  ```csharp
  public async IAsyncEnumerable<TimeTick> StreamServerTime(CallContext context = default)
  {
      _logger.LogInformation("开始服务器时间流");
      var cancellationToken = context?.CancellationToken ?? CancellationToken.None;
      
      try
      {
          for (int i = 0; i < 60; i++)
          {
              cancellationToken.ThrowIfCancellationRequested();
              yield return new TimeTick
              {
                  Timestamp = DateTime.Now,
                  TickNumber = i + 1
              };
              await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
          }
      }
      finally
      {
          _logger.LogInformation("服务器时间流已结束");
      }
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T7, T9, T10 并行)
  - **Blocked By**: T5, T6

  **Acceptance Criteria**:
  - 使用 async IAsyncEnumerable<T> 返回类型
  - 正确处理 CancellationToken
  - 使用 try-finally 确保资源清理
  - 包含适当的日志记录

  **QA Scenarios**:
  - **Scenario**: 验证流式方法编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Server`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-8-server-stream.txt

  **Commit**: YES (与 T7 合并)
  - Message: "feat(server): 实现服务器流式 RPC 服务"

---

- [x] **9. 实现客户端流式 RPC 服务**

  **What to do**:
  实现客户端流式 RPC 方法 SumNumbers：
  ```csharp
  public async ValueTask<SumResult> SumNumbers(
      IAsyncEnumerable<NumberSequence> numbers, 
      CallContext context = default)
  {
      _logger.LogInformation("开始接收数字流");
      var cancellationToken = context?.CancellationToken ?? CancellationToken.None;
      
      long sum = 0;
      int count = 0;
      
      await foreach (var number in numbers.WithCancellation(cancellationToken))
      {
          sum += number.Value;
          count++;
          _logger.LogDebug("收到数字: {Value}, 当前总和: {Sum}", number.Value, sum);
      }
      
      _logger.LogInformation("数字流接收完成，共 {Count} 个数字，总和 {Sum}", count, sum);
      
      return new SumResult
      {
          Sum = sum,
          Count = count
      };
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T7, T8, T10 并行)
  - **Blocked By**: T5, T6

  **Acceptance Criteria**:
  - 正确接收 IAsyncEnumerable<T> 参数
  - 使用 await foreach 消费流
  - 正确处理 CancellationToken
  - 返回计算结果

  **QA Scenarios**:
  - **Scenario**: 验证客户端流式方法编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Server`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-9-client-stream.txt

  **Commit**: YES (与 T7 合并)
  - Message: "feat(server): 实现客户端流式 RPC 服务"

---

- [x] **10. 实现双向流式 RPC 服务**

  **What to do**:
  实现双向流式 RPC 方法 Chat：
  ```csharp
  public async IAsyncEnumerable<ChatMessage> Chat(
      IAsyncEnumerable<ChatMessage> messages, 
      CallContext context = default)
  {
      _logger.LogInformation("开始聊天会话");
      var cancellationToken = context?.CancellationToken ?? CancellationToken.None;
      
      await foreach (var message in messages.WithCancellation(cancellationToken))
      {
          _logger.LogInformation("收到来自 {User} 的消息: {Content}", 
              message.UserName, message.Content);
          
          // 回复消息
          yield return new ChatMessage
          {
              UserName = "Server",
              Content = $"收到你的消息: '{message.Content}'",
              Timestamp = DateTime.Now
          };
      }
      
      _logger.LogInformation("聊天会话已结束");
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T7, T8, T9 并行)
  - **Blocked By**: T5, T6

  **Acceptance Criteria**:
  - 同时接收和发送 IAsyncEnumerable
  - 正确处理双向流
  - 响应每条接收到的消息

  **QA Scenarios**:
  - **Scenario**: 验证双向流式方法编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Server`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-10-bidi-stream.txt

  **Commit**: YES (与 T7 合并)
  - Message: "feat(server): 实现双向流式 RPC 服务"

---

- [x] **11. 配置服务器依赖注入和反射**

  **What to do**:
  配置 Program.cs：
  1. 注册 Code-First gRPC 服务
  2. 注册反射服务
  3. 注册 GreeterService
  4. 配置日志和 HTTPS
  5. 映射 gRPC 端点

  ```csharp
  using ProtoBuf.Grpc.Server;

  var builder = WebApplication.CreateBuilder(args);

  // 添加 Code-First gRPC 服务
  builder.Services.AddCodeFirstGrpc(options =>
  {
      options.EnableDetailedErrors = true;
  });

  // 添加 Code-First 反射服务
  builder.Services.AddCodeFirstGrpcReflection();

  // 注册服务实现
  builder.Services.AddScoped<IGreeterService, GreeterService>();

  var app = builder.Build();

  // 注册 gRPC 服务
  app.MapGrpcService<GreeterService>();
  
  // 注册反射服务（用于 Postman 调试）
  app.MapCodeFirstGrpcReflectionService();

  // 健康检查端点
  app.MapGet("/", () => "gRPC Code-First Server is running!");

  app.Run();
  ```

  **Must NOT do**:
  - 不要配置认证/授权（保持示例简洁）

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: NO（必须在 T7-T10 之后）
  - **Blocked By**: T7, T8, T9, T10
  - **Blocks**: T12-T16

  **Acceptance Criteria**:
  - AddCodeFirstGrpc 正确配置
  - AddCodeFirstGrpcReflection 已添加
  - MapGrpcService 正确映射
  - MapCodeFirstGrpcReflectionService 已添加
  - HTTPS 配置正确

  **QA Scenarios**:
  - **Scenario**: 验证服务器启动
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Server`
      2. `cd GrpcCodeFirst.Server && timeout 5 dotnet run` 或检查是否有编译错误
    - Expected: 服务器可编译且无运行时错误
    - Evidence: .sisyphus/evidence/task-11-server-config.txt

  **Commit**: YES
  - Message: "feat(server): 配置依赖注入和反射服务"

---

### Wave 3: 客户端与测试

- [x] **12. 实现客户端一元调用**

  **What to do**:
  在 Client 项目中实现一元 RPC 调用示例：
  ```csharp
  using Grpc.Net.Client;
  using ProtoBuf.Grpc.Client;
  using GrpcCodeFirst.Contracts;

  // 创建 gRPC 通道
  var channel = GrpcChannel.ForAddress("https://localhost:5001", new GrpcChannelOptions
  {
      HttpHandler = new HttpClientHandler
      {
          ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
      }
  });

  // 创建客户端
  var client = GrpcClientFactory.CreateGrpcService<IGreeterService>(channel);

  // 调用一元 RPC
  Console.WriteLine("=== 测试一元 RPC ===");
  var reply = await client.SayHello(new HelloRequest { Name = "World" });
  Console.WriteLine($"响应: {reply.Message}");
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T13, T14 并行)
  - **Blocked By**: T11
  - **Blocks**: T15, T16

  **Acceptance Criteria**:
  - 正确创建 GrpcChannel
  - 使用 CreateGrpcService 创建客户端
  - 处理 HTTPS 证书验证
  - 输出清晰的结果

  **QA Scenarios**:
  - **Scenario**: 验证客户端编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Client`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-12-client-unary.txt

  **Commit**: YES
  - Message: "feat(client): 实现一元 RPC 调用"

---

- [x] **13. 实现客户端流式调用**

  **What to do**:
  实现所有流式 RPC 调用示例：
  1. **服务器流式**：使用 await foreach 消费流
  2. **客户端流式**：创建 IAsyncEnumerable 发送数据
  3. **双向流式**：同时发送和接收

  ```csharp
  // 服务器流式
  Console.WriteLine("\n=== 测试服务器流式 RPC ===");
  await foreach (var tick in client.StreamServerTime())
  {
      Console.WriteLine($"时间戳 {tick.TickNumber}: {tick.Timestamp:HH:mm:ss}");
  }

  // 客户端流式
  Console.WriteLine("\n=== 测试客户端流式 RPC ===");
  async IAsyncEnumerable<NumberSequence> GenerateNumbers()
  {
      for (int i = 1; i <= 10; i++)
      {
          yield return new NumberSequence { Value = i };
          await Task.Delay(100);
      }
  }
  
  var sumResult = await client.SumNumbers(GenerateNumbers());
  Console.WriteLine($"总和: {sumResult.Sum}, 数量: {sumResult.Count}");

  // 双向流式
  Console.WriteLine("\n=== 测试双向流式 RPC ===");
  async IAsyncEnumerable<ChatMessage> GenerateMessages()
  {
      for (int i = 1; i <= 5; i++)
      {
          yield return new ChatMessage
          {
              UserName = "Client",
              Content = $"消息 {i}"
          };
          await Task.Delay(500);
      }
  }
  
  await foreach (var response in client.Chat(GenerateMessages()))
  {
      Console.WriteLine($"[{response.Timestamp:HH:mm:ss}] {response.UserName}: {response.Content}");
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T12, T14 并行)
  - **Blocked By**: T11
  - **Blocks**: T15, T16

  **Acceptance Criteria**:
  - 正确实现服务器流式消费
  - 正确实现客户端流式生成
  - 正确实现双向流式
  - 包含适当的延迟和输出

  **QA Scenarios**:
  - **Scenario**: 验证流式调用代码编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Client`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-13-client-stream.txt

  **Commit**: YES
  - Message: "feat(client): 实现流式 RPC 调用"

---

- [x] **14. 配置客户端通道工厂**

  **What to do**:
  添加 appsettings.json 配置，实现 IHostedService：
  ```csharp
  // Program.cs
  using Microsoft.Extensions.DependencyInjection;
  using Microsoft.Extensions.Hosting;

  var builder = Host.CreateApplicationBuilder(args);

  // 配置 gRPC 客户端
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

  builder.Services.AddScoped<IGreeterService>(provider =>
  {
      var channel = provider.GetRequiredService<GrpcChannel>();
      return GrpcClientFactory.CreateGrpcService<IGreeterService>(channel);
  });

  builder.Services.AddHostedService<GrpcClientWorker>();

  var host = builder.Build();
  host.Run();

  // GrpcClientWorker.cs
  public class GrpcClientWorker : IHostedService
  {
      private readonly IGreeterService _client;
      private readonly ILogger<GrpcClientWorker> _logger;

      public GrpcClientWorker(IGreeterService client, ILogger<GrpcClientWorker> logger)
      {
          _client = client;
          _logger = logger;
      }

      public async Task StartAsync(CancellationToken cancellationToken)
      {
          // 执行所有 RPC 调用
          // ...
      }

      public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
  }
  ```

  **Must NOT do**:
  - 不要硬编码服务器地址（使用配置）

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T12, T13 并行)
  - **Blocked By**: T11

  **Acceptance Criteria**:
  - 使用 IHostedService 模式
  - 依赖注入配置正确
  - appsettings.json 配置存在
  - 通道可重用

  **QA Scenarios**:
  - **Scenario**: 验证客户端配置编译
    - Tool: Bash
    - Steps:
      1. `dotnet build GrpcCodeFirst.Client`
    - Expected: 编译成功
    - Evidence: .sisyphus/evidence/task-14-client-config.txt

  **Commit**: YES
  - Message: "feat(client): 配置依赖注入和通道工厂"

---

- [x] **15. 编写单元测试**

  **What to do**:
  使用 Moq 编写服务实现的单元测试：
  ```csharp
  public class GreeterServiceTests
  {
      private readonly Mock<ILogger<GreeterService>> _loggerMock;
      private readonly GreeterService _service;

      public GreeterServiceTests()
      {
          _loggerMock = new Mock<ILogger<GreeterService>>();
          _service = new GreeterService(_loggerMock.Object);
      }

      [Fact]
      public async Task SayHello_ReturnsCorrectMessage()
      {
          // Arrange
          var request = new HelloRequest { Name = "Test" };

          // Act
          var result = await _service.SayHello(request);

          // Assert
          Assert.Contains("Test", result.Message);
      }

      [Fact]
      public async Task SumNumbers_ReturnsCorrectSum()
      {
          // Arrange
          async IAsyncEnumerable<NumberSequence> GenerateNumbers()
          {
              yield return new NumberSequence { Value = 1 };
              yield return new NumberSequence { Value = 2 };
              yield return new NumberSequence { Value = 3 };
          }

          // Act
          var result = await _service.SumNumbers(GenerateNumbers());

          // Assert
          Assert.Equal(6, result.Sum);
          Assert.Equal(3, result.Count);
      }
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `deep`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T16, T17 并行)
  - **Blocked By**: T5, T6, T7-T11

  **Acceptance Criteria**:
  - 使用 Moq 模拟依赖
  - 测试一元 RPC 方法
  - 测试流式 RPC 方法
  - 测试覆盖率 > 70%

  **QA Scenarios**:
  - **Scenario**: 运行单元测试
    - Tool: Bash
    - Steps:
      1. `dotnet test GrpcCodeFirst.Tests --filter Category=Unit`
    - Expected: 所有测试通过
    - Evidence: .sisyphus/evidence/task-15-unit-tests.txt

  **Commit**: YES
  - Message: "test: 添加单元测试"

---

- [x] **16. 编写集成测试**

  **What to do**:
  使用 TestServer 编写真实的 gRPC 集成测试：
  ```csharp
  public class GreeterServiceIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
  {
      private readonly WebApplicationFactory<Program> _factory;
      private readonly IGreeterService _client;

      public GreeterServiceIntegrationTests(WebApplicationFactory<Program> factory)
      {
          _factory = factory.WithWebHostBuilder(builder =>
          {
              // 测试配置
          });

          var channel = _factory.Services.GetRequiredService<GrpcChannel>();
          _client = GrpcClientFactory.CreateGrpcService<IGreeterService>(channel);
      }

      [Fact]
      public async Task SayHello_Integration_ReturnsCorrectMessage()
      {
          // Arrange
          var request = new HelloRequest { Name = "Integration" };

          // Act
          var result = await _client.SayHello(request);

          // Assert
          Assert.Contains("Integration", result.Message);
      }

      [Fact]
      public async Task StreamServerTime_Integration_ReturnsMultipleTicks()
      {
          // Arrange
          var ticks = new List<TimeTick>();

          // Act
          await foreach (var tick in _client.StreamServerTime().Take(3))
          {
              ticks.Add(tick);
          }

          // Assert
          Assert.Equal(3, ticks.Count);
      }
  }

  // TestServer 配置
  [CollectionDefinition("Integration")]
  public class IntegrationTestCollection : ICollectionFixture<WebApplicationFactory<Program>>
  {
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `deep`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T15, T17 并行)
  - **Blocked By**: T11

  **Acceptance Criteria**:
  - 使用 WebApplicationFactory
  - 测试所有 RPC 模式
  - 真实服务器启动和关闭
  - 使用 Xunit 的 IClassFixture

  **QA Scenarios**:
  - **Scenario**: 运行集成测试
    - Tool: Bash
    - Steps:
      1. `dotnet test GrpcCodeFirst.Tests --filter Category=Integration`
    - Expected: 所有测试通过
    - Evidence: .sisyphus/evidence/task-16-integration-tests.txt

  **Commit**: YES
  - Message: "test: 添加集成测试"

---

- [x] **17. 编写 README 文档**

  **What to do**:
  创建详细的 README.md：
  1. 项目概述
  2. 功能特性
  3. 技术栈
  4. 快速开始指南
  5. 项目结构说明
  6. 运行步骤
  7. 测试命令
  8. 配置说明
  9. API 文档
  10. 常见问题
  11. 参考资料

  **Recommended Agent Profile**:
  - **Category**: `writing`
  - **Skills**: []

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T15, T16 并行)
  - **Blocked By**: T1-T14

  **Acceptance Criteria**:
  - 包含所有必要章节
  - 有代码示例
  - 有项目结构图
  - 有运行截图或说明
  - 中文文档

  **QA Scenarios**:
  - **Scenario**: 验证 README 存在
    - Tool: Bash
    - Steps:
      1. `ls README.md`
      2. `head -50 README.md`
    - Expected: 文件存在，内容完整
    - Evidence: .sisyphus/evidence/task-17-readme.txt

  **Commit**: YES
  - Message: "docs: 添加详细 README 文档"

---

### Wave 4: 验证与完善

- [x] **18. 运行所有测试并修复问题**

  **What to do**:
  1. 运行完整的单元测试套件
  2. 运行完整的集成测试套件
  3. 检查代码覆盖率
  4. 修复任何失败的测试
  5. 修复任何编译警告

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`test-runner-1.0.0`, `debug-pro-1.0.0`]

  **Parallelization**:
  - **Can Run In Parallel**: NO（必须顺序执行）
  - **Blocked By**: T15, T16
  - **Blocks**: T19, T20, F1-F4

  **Acceptance Criteria**:
  ```bash
  dotnet test --verbosity normal
  # 预期输出：
  # 总测试数: [N]
  # 通过: [N]
  # 失败: 0
  ```

  **QA Scenarios**:
  - **Scenario**: 完整测试运行
    - Tool: Bash
    - Steps:
      1. `dotnet test --verbosity normal > test-results.txt`
      2. `cat test-results.txt | grep -E "(Total|Passe|Failed)"`
    - Expected: 无失败测试
    - Evidence: .sisyphus/evidence/task-18-test-results.txt

  **Commit**: YES
  - Message: "test: 修复测试问题，确保全部通过"

---

- [x] **19. 代码审查和质量检查**

  **What to do**:
  1. 运行代码分析器
  2. 检查代码风格一致性
  3. 验证 XML 文档注释完整性
  4. 检查是否有硬编码值
  5. 验证异常处理完整性

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: NO
  - **Blocked By**: T18

  **Acceptance Criteria**:
  ```bash
  dotnet build --verbosity quiet  # 无警告
  dotnet format --verify-no-changes  # 格式正确
  ```

  **QA Scenarios**:
  - **Scenario**: 代码质量检查
    - Tool: Bash
    - Steps:
      1. `dotnet build --verbosity quiet 2>&1 | grep -i "warning" | wc -l`
      2. 预期结果为 0
    - Expected: 无警告
    - Evidence: .sisyphus/evidence/task-19-quality.txt

  **Commit**: YES
  - Message: "style: 代码格式化和质量改进"

---

- [x] **20. 端到端验证**

  **What to do**:
  1. 启动服务器（后台）
  2. 运行客户端
  3. 验证所有 RPC 调用成功
  4. 验证流式传输正常
  5. 检查日志输出

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`dotnet-backend-patterns`]

  **Parallelization**:
  - **Can Run In Parallel**: NO
  - **Blocked By**: T18, T19
  - **Blocks**: F1-F4

  **Acceptance Criteria**:
  - 服务器启动无错误
  - 客户端成功连接
  - 所有 4 种 RPC 模式工作正常
  - 日志输出正确

  **QA Scenarios**:
  - **Scenario**: 端到端测试
    - Tool: Bash + tmux
    - Steps:
      1. 窗口 1: `cd GrpcCodeFirst.Server && dotnet run`
      2. 等待 "Now listening on"
      3. 窗口 2: `cd GrpcCodeFirst.Client && dotnet run`
      4. 观察输出，确认所有 RPC 成功
    - Expected: 服务器和客户端都正常运行，输出预期结果
    - Evidence: .sisyphus/evidence/task-20-e2e.txt

  **Commit**: YES (如有必要修复)
  - Message: "fix: 修复端到端测试中发现的问题"

---
### Wave 5: 增强功能

- [x] **21. 添加 Docker 支持**

  **What to do**:
  1. 创建 `Dockerfile` 用于服务器项目
  2. 创建 `docker-compose.yml` 编排服务器和客户端
  3. 配置多阶段构建优化镜像大小
  4. 添加 `.dockerignore` 文件

  **Dockerfile 示例**:
  ```dockerfile
  # 阶段 1: 构建
  FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
  WORKDIR /src
  COPY . .
  RUN dotnet restore GrpcCodeFirst.Server/GrpcCodeFirst.Server.csproj
  RUN dotnet publish GrpcCodeFirst.Server -c Release -o /app/publish

  # 阶段 2: 运行
  FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
  WORKDIR /app
  COPY --from=build /app/publish .
  EXPOSE 5001
  ENTRYPOINT ["dotnet", "GrpcCodeFirst.Server.dll"]
  ```

  **docker-compose.yml 示例**:
  ```yaml
  version: '3.8'
  services:
    server:
      build:
        context: .
        dockerfile: GrpcCodeFirst.Server/Dockerfile
      ports:
        - "5001:5001"
      environment:
        - ASPNETCORE_ENVIRONMENT=Production
    client:
      build:
        context: .
        dockerfile: GrpcCodeFirst.Client/Dockerfile
      depends_on:
        - server
      environment:
        - Grpc__ServerUrl=http://server:5001
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: []

  **Parallelization**:
  - **Can Run In Parallel**: YES (与 T22-T29 并行)
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - `docker build -t grpc-server .` 成功
  - `docker-compose up` 启动服务
  - 客户端能通过 Docker 网络连接到服务器

  **QA Scenarios**:
  - **Scenario**: 构建 Docker 镜像
    - Tool: Bash
    - Steps:
      1. `docker build -t grpc-codefirst-server -f GrpcCodeFirst.Server/Dockerfile .`
      2. `docker images | grep grpc-codefirst`
    - Expected: 镜像构建成功
    - Evidence: .sisyphus/evidence/task-21-docker.txt

  **Commit**: YES
  - Message: "chore: 添加 Docker 和 docker-compose 支持"

---

- [x] **22. 实现 gRPC 健康检查服务**

  **What to do**:
  1. 安装 `Grpc.HealthCheck` 包
  2. 配置健康检查服务
  3. 实现自定义健康检查逻辑
  4. 添加健康检查端点映射

  **Program.cs 配置**:
  ```csharp
  builder.Services.AddGrpcHealthChecks()
      .AddCheck("GreeterService", () => HealthCheckResult.Healthy());
  
  app.MapGrpcHealthChecksService();
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - 健康检查服务可用
  - `grpc_health_probe` 或类似工具可访问
  - 返回正确的健康状态

  **QA Scenarios**:
  - **Scenario**: 验证健康检查端点
    - Tool: Bash
    - Steps:
      1. 启动服务器
      2. `grpcurl -plaintext localhost:5001 grpc.health.v1.Health/Check`
    - Expected: 返回 HEALTHY 状态
    - Evidence: .sisyphus/evidence/task-22-health.txt

  **Commit**: YES
  - Message: "feat: 添加 gRPC 健康检查服务"

---

- [x] **23. 添加中间件示例**

  **What to do**:
  实现以下中间件：
  1. **日志中间件** - 记录请求/响应信息
  2. **超时中间件** - 设置 RPC 调用超时
  3. **重试中间件** - 失败时自动重试
  4. **指标中间件** - Prometheus/OpenTelemetry 指标收集

  **示例代码**:
  ```csharp
  // 日志中间件
  public class LoggingInterceptor : Interceptor
  {
      public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(...)
      {
          _logger.LogInformation("处理请求: {Method}", context.Method);
          var response = await continuation(request, context);
          _logger.LogInformation("请求完成: {Method}", context.Method);
          return response;
      }
  }

  // 配置
  builder.Services.AddGrpc(options =>
  {
      options.Interceptors.Add<LoggingInterceptor>();
      options.Interceptors.Add<TimeoutInterceptor>();
  });
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - 实现至少 3 种中间件
  - 每个中间件有独立类
  - 正确配置到 gRPC 管道
  - 包含单元测试

  **QA Scenarios**:
  - **Scenario**: 验证中间件生效
    - Tool: Bash
    - Steps:
      1. 调用 RPC 方法
      2. 检查日志输出包含中间件信息
    - Expected: 中间件功能正常工作
    - Evidence: .sisyphus/evidence/task-23-middleware.txt

  **Commit**: YES
  - Message: "feat: 添加 gRPC 中间件示例（日志、超时、重试）"

---

- [x] **24. 添加 OpenAPI/Swagger 支持**

  **What to do**:
  1. 安装 `Microsoft.AspNetCore.Grpc.Swagger` 包
  2. 启用 gRPC JSON transcoding
  3. 配置 Swagger UI
  4. 添加 HTTP/REST 端点

  **Program.cs 配置**:
  ```csharp
  builder.Services.AddGrpcSwagger();
  builder.Services.AddSwaggerGen(c =>
  {
      c.SwaggerDoc("v1", new OpenApiInfo { Title = "gRPC API", Version = "v1" });
  });

  app.UseSwagger();
  app.UseSwaggerUI();
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - Swagger UI 可访问 (`/swagger`)
  - 显示 gRPC 服务文档
  - 可通过 HTTP/REST 调用 gRPC 方法

  **QA Scenarios**:
  - **Scenario**: 验证 Swagger UI
    - Tool: Bash
    - Steps:
      1. `curl http://localhost:5001/swagger`
    - Expected: 返回 Swagger UI HTML
    - Evidence: .sisyphus/evidence/task-24-swagger.txt

  **Commit**: YES
  - Message: "feat: 添加 OpenAPI/Swagger 和 HTTP/REST 转换支持"

---

- [x] **25. 添加性能基准测试**

  **What to do**:
  1. 创建 Benchmark 项目 `GrpcCodeFirst.Benchmarks`
  2. 安装 `BenchmarkDotNet` 包
  3. 为每种 RPC 模式编写基准测试
  4. 对比与 REST API 的性能

  **示例代码**:
  ```csharp
  [MemoryDiagnoser]
  public class RpcBenchmarks
  {
      private IGreeterService _client;
      
      [GlobalSetup]
      public void Setup() { /* 初始化 */ }
      
      [Benchmark]
      public async Task UnaryRpc() => await _client.SayHello(new HelloRequest { Name = "Test" });
      
      [Benchmark]
      public async Task ServerStreaming() { /* 流式基准 */ }
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: []

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - Benchmark 项目可运行
  - 包含所有 RPC 模式的基准测试
  - 生成性能报告

  **QA Scenarios**:
  - **Scenario**: 运行基准测试
    - Tool: Bash
    - Steps:
      1. `dotnet run -c Release -p GrpcCodeFirst.Benchmarks`
    - Expected: 生成 BenchmarkDotNet 报告
    - Evidence: .sisyphus/evidence/task-25-benchmark.txt

  **Commit**: YES
  - Message: "perf: 添加 BenchmarkDotNet 性能基准测试"

---

- [x] **26. 实现配置热重载**

  **What to do**:
  1. 配置 `IOptionsMonitor` 用于运行时配置更新
  2. 实现配置变更监听
  3. 添加示例：日志级别热切换
  4. 添加示例：gRPC 选项热更新

  **示例代码**:
  ```csharp
  // appsettings.json
  {
      "GrpcOptions": {
          "MaxReceiveMessageSize": 4194304,
          "EnableDetailedErrors": true
      }
  }

  // 使用 IOptionsMonitor
  public class GreeterService : IGreeterService
  {
      private readonly IOptionsMonitor<GrpcOptions> _options;
      
      public GreeterService(IOptionsMonitor<GrpcOptions> options)
      {
          _options = options;
          _options.OnChange(o => _logger.LogInformation("配置已更新"));
      }
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - 修改 appsettings.json 后配置自动更新
  - 服务无需重启即可应用新配置
  - 包含配置变更日志

  **QA Scenarios**:
  - **Scenario**: 验证热重载
    - Tool: Bash
    - Steps:
      1. 启动服务器
      2. 修改 appsettings.json
      3. 观察日志输出配置变更
    - Expected: 配置变更被识别并应用
    - Evidence: .sisyphus/evidence/task-26-hotreload.txt

  **Commit**: YES
  - Message: "feat: 添加配置热重载支持"

---

- [x] **27. 添加认证/授权示例 (JWT)**

  **What to do**:
  1. 安装 `Microsoft.AspNetCore.Authentication.JwtBearer`
  2. 配置 JWT 认证中间件
  3. 实现 Token 生成服务
  4. 保护 gRPC 服务方法
  5. 客户端携带 Token 调用

  **Program.cs 配置**:
  ```csharp
  builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
          options.TokenValidationParameters = new TokenValidationParameters
          {
              ValidateIssuer = true,
              ValidateAudience = true,
              IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-secret-key"))
          };
      });

  app.UseAuthentication();
  ```

  **服务保护**:
  ```csharp
  [Authorize]
  public class GreeterService : IGreeterService { }
  ```

  **客户端配置**:
  ```csharp
  var headers = new Metadata();
  headers.Add("Authorization", $"Bearer {token}");
  var reply = await client.SayHello(request, new CallOptions(headers));
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`security-auditor`, `reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - JWT 认证配置正确
  - 未认证请求被拒绝
  - 认证请求成功访问
  - 客户端正确携带 Token

  **QA Scenarios**:
  - **Scenario**: 验证认证流程
    - Tool: Bash
    - Steps:
      1. 无 Token 调用 → 预期 401
      2. 携带有效 Token 调用 → 预期 200
    - Expected: 认证机制正常工作
    - Evidence: .sisyphus/evidence/task-27-auth.txt

  **Commit**: YES
  - Message: "feat: 添加 JWT 认证和授权支持"

---

- [x] **28. 添加 gRPC 拦截器示例**

  **What to do**:
  1. 实现服务端拦截器
  2. 实现客户端拦截器
  3. 实现流式 RPC 拦截器
  4. 添加错误处理和重试逻辑

  **服务端拦截器示例**:
  ```csharp
  public class ServerLoggingInterceptor : Interceptor
  {
      public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(...)
      {
          var stopwatch = Stopwatch.StartNew();
          try
          {
              return await continuation(request, context);
          }
          finally
          {
              _logger.LogInformation("请求 {Method} 耗时 {ElapsedMs}ms", 
                  context.Method, stopwatch.ElapsedMilliseconds);
          }
      }
  }
  ```

  **客户端拦截器示例**:
  ```csharp
  public class ClientRetryInterceptor : Interceptor
  {
      public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(...)
      {
          // 实现重试逻辑
      }
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - 服务端拦截器实现
  - 客户端拦截器实现
  - 流式 RPC 拦截器实现
  - 包含重试和错误处理示例

  **QA Scenarios**:
  - **Scenario**: 验证拦截器生效
    - Tool: Bash
    - Steps:
      1. 调用 RPC 方法
      2. 验证拦截器日志输出
    - Expected: 拦截器捕获并处理请求
    - Evidence: .sisyphus/evidence/task-28-interceptor.txt

  **Commit**: YES
  - Message: "feat: 添加 gRPC 拦截器示例（服务端和客户端）"

---

- [x] **29. 添加结构化日志 (Serilog)**

  **What to do**:
  1. 安装 Serilog 相关包
  2. 配置 Serilog 日志提供程序
  3. 添加结构化日志输出（JSON）
  4. 配置日志级别和筛选
  5. 添加日志上下文（CorrelationId）

  **Program.cs 配置**:
  ```csharp
  using Serilog;

  Log.Logger = new LoggerConfiguration()
      .MinimumLevel.Debug()
      .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
      .Enrich.FromLogContext()
      .WriteTo.Console(new JsonFormatter())
      .WriteTo.File("logs/grpc-.log", rollingInterval: RollingInterval.Day)
      .CreateLogger();

  builder.Host.UseSerilog();
  ```

  **使用示例**:
  ```csharp
  using (_logger.BeginScope(new { CorrelationId = Guid.NewGuid() }))
  {
      _logger.LogInformation("处理请求: {Request}", request);
  }
  ```

  **Recommended Agent Profile**:
  - **Category**: `unspecified-high`
  - **Skills**: [`reviewing-dotnet-code`]

  **Parallelization**:
  - **Can Run In Parallel**: YES
  - **Blocked By**: T20

  **Acceptance Criteria**:
  - Serilog 配置正确
  - 输出 JSON 格式结构化日志
  - 包含 CorrelationId 上下文
  - 支持文件滚动日志

  **QA Scenarios**:
  - **Scenario**: 验证结构化日志
    - Tool: Bash
    - Steps:
      1. 启动服务器
      2. 调用 RPC 方法
      3. 检查日志输出格式
    - Expected: 输出 JSON 格式日志，包含结构化字段
    - Evidence: .sisyphus/evidence/task-29-serilog.txt

  **Commit**: YES
  - Message: "feat: 添加 Serilog 结构化日志支持"

---


## Final Verification Wave (MANDATORY)

> 4 个审查代理并行运行，全部通过后才能完成。

- [x] **F1. 计划合规审计** — `oracle`
  
  **任务**: 审查整个计划的实现
  
  **验证清单**:
  - [ ] 所有 "Must Have" 已存在（检查所有 TODO 状态）
  - [ ] 所有 "Must NOT Have" 不存在（搜索禁止的模式）
  - [ ] 所有任务有实现证据（.sisyphus/evidence/ 文件）
  - [ ] 交付物与计划一致
  - [ ] 代码符合 C# 最佳实践
  - [ ] 测试覆盖率 > 70%
  - [ ] README 完整
  
  **输出**: `Must Have [8/8] | Must NOT Have [3/3] | Tasks [29/29] | VERDICT: APPROVE/REJECT`

---

- [x] **F2. 代码质量审查** — `reviewing-dotnet-code`
  
  **任务**: 代码质量和风格审查
  
  **检查项**:
  - [ ] `dotnet build` 无警告
  - [ ] 无 `as any` 或 `#nullable disable`
  - [ ] 无空 catch 块
  - [ ] 无未使用的 using
  - [ ] XML 文档注释完整
  - [ ] 遵循 SOLID 原则
  - [ ] 正确使用 async/await
  - [ ] 可空引用类型正确
  
  **输出**: `Build [PASS] | Warnings [0] | Style [PASS] | Patterns [PASS] | VERDICT`

---

- [x] **F3. 集成验证** — `test-runner-1.0.0`
  
  **任务**: 运行所有测试和验证
  
  **步骤**:
  1. `dotnet restore`
  2. `dotnet build --verbosity quiet`
  3. `dotnet test --verbosity normal`
  4. `dotnet test --filter Category=Integration`
  5. 验证测试覆盖率报告
  
  **输出**: `Restore [OK] | Build [OK] | Tests [N/N pass] | Coverage [X%] | VERDICT`

---

- [x] **F4. 文档完整性检查** — `writing`
  
  **任务**: 审查文档完整性
  
  **检查项**:
  - [ ] README.md 存在且完整
  - [ ] 包含快速开始指南
  - [ ] 包含项目结构说明
  - [ ] 包含 API 文档
  - [ ] 代码注释清晰
  - [ ] 包含故障排除指南
  
  **输出**: `README [COMPLETE] | Comments [PASS] | Structure [OK] | VERDICT`

---

## Commit Strategy (Git 提交策略)

> **⚠️ 强制要求**：每个任务完成后必须提交并推送到远程仓库！

### Git 提交流程（每个任务必须执行）

```bash
# 1. 查看所有变更
git status
git diff --stat

# 2. 添加所有变更到暂存区
git add .

# 3. 提交（使用下表中的提交消息）
git commit -m "<提交消息>"

# 4. 推送到远程仓库
git push origin main

# 5. 验证提交成功
git log --oneline -1
```

### 提交记录表

| 任务 | 提交消息 | 涉及文件 |
|------|----------|----------|
| T1 | `chore: 初始化解决方案和项目结构` | *.csproj, *.slnx |
| T2 | `chore: 添加共享契约项目` | GrpcCodeFirst.Contracts/ |
| T3 | `chore: 添加 NuGet 包引用` | *.csproj |
| T4 | `chore: 添加代码风格配置` | .editorconfig |
| T5 | `feat(contracts): 添加共享消息契约` | Contracts/Messages/*.cs |
| T6 | `feat(contracts): 添加服务接口契约` | Contracts/Interfaces/*.cs |
| T7 | `feat(server): 实现一元 RPC 服务` | Server/Services/GreeterService.cs |
| T8 | `feat(server): 实现服务器流式 RPC` | Server/Services/GreeterService.cs |
| T9 | `feat(server): 实现客户端流式 RPC` | Server/Services/GreeterService.cs |
| T10 | `feat(server): 实现双向流式 RPC` | Server/Services/GreeterService.cs |
| T11 | `feat(server): 配置依赖注入和反射` | Server/Program.cs |
| T12 | `feat(client): 实现一元 RPC 调用` | Client/Program.cs |
| T13 | `feat(client): 实现流式 RPC 调用` | Client/Program.cs |
| T14 | `feat(client): 配置通道工厂` | Client/*.cs, appsettings.json |
| T15 | `test: 添加单元测试` | Tests/Unit/*.cs |
| T16 | `test: 添加集成测试` | Tests/Integration/*.cs |
| T17 | `docs: 添加 README 文档` | README.md |
| T18 | `test: 确保所有测试通过` | 测试文件 |
| T19 | `style: 代码格式化` | 源代码 |
| T20 | `fix: 修复端到端测试问题` | 如有必要 |
| T21 | `chore: 添加 Docker 支持` | Dockerfile, docker-compose.yml |
| T22 | `feat: 添加健康检查服务` | Server/Health/ |
| T23 | `feat: 添加 gRPC 中间件` | Server/Middleware/ |
| T24 | `feat: 添加 Swagger 支持` | Server/Swagger/ |
| T25 | `perf: 添加基准测试` | Benchmarks/ |
| T26 | `feat: 添加配置热重载` | Server/Configuration/ |
| T27 | `feat: 添加 JWT 认证` | Server/Auth/, Client/Auth/ |
| T28 | `feat: 添加 gRPC 拦截器` | Server/Interceptors/ |
| T29 | `feat: 添加 Serilog 日志` | Server/Logging/ |

### 提交消息示例

```bash
# T1 示例
 git add .
git commit -m "chore: 初始化解决方案和项目结构

- 创建 GrpcCodeFirst.slnx 解决方案 (.NET 10 新格式)
- 添加 Server/Client/Tests 项目
- 配置基础项目结构"
git push origin main

# T7 示例
git add .
git commit -m "feat(server): 实现一元 RPC 服务

- 实现 IGreeterService.SayHello 方法
- 添加 ILogger 依赖注入
- 返回问候消息"
git push origin main
```


| 任务 | 消息 | 文件 |
|------|------|------|
| T1 | `chore: 创建解决方案和项目结构` | .csproj, .slnx |
| T2 | `chore: 添加共享契约项目` | Contracts/ |
| T3 | `chore: 添加 NuGet 包引用` | .csproj |
| T4 | `chore: 添加代码风格和可空引用类型配置` | .editorconfig |
| T5 | `feat(contracts): 添加共享消息契约` | Contracts/Messages/ |
| T6 | `feat(contracts): 添加服务接口契约` | Contracts/Interfaces/ |
| T7-T10 | `feat(server): 实现 gRPC 服务` | Server/Services/ |
| T11 | `feat(server): 配置依赖注入和反射服务` | Server/Program.cs |
| T12-T14 | `feat(client): 实现 gRPC 客户端` | Client/Program.cs |
| T15 | `test: 添加单元测试` | Tests/Unit/ |
| T16 | `test: 添加集成测试` | Tests/Integration/ |
| T17 | `docs: 添加详细 README 文档` | README.md |
| T18 | `test: 修复测试问题，确保全部通过` | 测试文件 |
| T19 | `style: 代码格式化和质量改进` | 源代码 |
| T20 | `fix: 修复端到端测试中发现的问题` | 如有必要 |
| T21 | `chore: 添加 Docker 和 docker-compose 支持` | Dockerfile, docker-compose.yml |
| T22 | `feat: 添加 gRPC 健康检查服务` | Server/Health/ |
| T23 | `feat: 添加 gRPC 中间件示例` | Server/Middleware/ |
| T24 | `feat: 添加 OpenAPI/Swagger 支持` | Server/Swagger/ |
| T25 | `perf: 添加 BenchmarkDotNet 性能基准测试` | Benchmarks/ |
| T26 | `feat: 添加配置热重载支持` | Server/Configuration/ |
| T27 | `feat: 添加 JWT 认证和授权支持` | Server/Auth/, Client/Auth/ |
| T28 | `feat: 添加 gRPC 拦截器示例` | Server/Interceptors/, Client/Interceptors/ |
| T29 | `feat: 添加 Serilog 结构化日志支持` | Server/Logging/, logs/ |
|------|------|------|
| T1 | `chore: 创建解决方案和项目结构` | .csproj, .slnx |
| T2 | `chore: 添加共享契约项目` | Contracts/ |
| T3 | `chore: 添加 NuGet 包引用` | .csproj |
| T4 | `chore: 添加代码风格和可空引用类型配置` | .editorconfig |
| T5 | `feat(contracts): 添加共享消息契约` | Contracts/Messages/ |
| T6 | `feat(contracts): 添加服务接口契约` | Contracts/Interfaces/ |
| T7-T10 | `feat(server): 实现 gRPC 服务` | Server/Services/ |
| T11 | `feat(server): 配置依赖注入和反射服务` | Server/Program.cs |
| T12-T14 | `feat(client): 实现 gRPC 客户端` | Client/Program.cs |
| T15 | `test: 添加单元测试` | Tests/Unit/ |
| T16 | `test: 添加集成测试` | Tests/Integration/ |
| T17 | `docs: 添加详细 README 文档` | README.md |
| T18 | `test: 修复测试问题，确保全部通过` | 测试文件 |
| T19 | `style: 代码格式化和质量改进` | 源代码 |
| T20 | `fix: 修复端到端测试中发现的问题` | 如有必要 |

---

## Success Criteria

### 验证命令
```bash
# 1. 构建项目
dotnet build
# Expected: 0 错误，0 警告

# 2. 运行所有测试
dotnet test --verbosity normal
# Expected: 所有测试通过

# 3. 检查代码覆盖率
dotnet test --collect:"XPlat Code Coverage"
# Expected: > 70% 覆盖率

# 4. 启动服务器（验证启动）
cd GrpcCodeFirst.Server && dotnet run --urls "https://localhost:5001"
# Expected: 服务器启动成功，监听端口

# 5. 运行客户端（验证连接）
cd GrpcCodeFirst.Client && dotnet run
# Expected: 客户端成功调用所有 RPC 方法

# 6. 验证 Docker 支持
docker build -t grpc-codefirst-server -f GrpcCodeFirst.Server/Dockerfile .
docker-compose up -d
# Expected: 镜像构建成功，服务启动

# 7. 验证健康检查
grpcurl -plaintext localhost:5001 grpc.health.v1.Health/Check
# Expected: 返回 HEALTHY 状态

# 8. 验证 Swagger UI
curl http://localhost:5001/swagger
# Expected: 返回 Swagger UI HTML

# 9. 验证 Serilog 日志
ls logs/
cat logs/grpc-*.log | head -20
# Expected: 存在日志文件，内容为 JSON 格式

# 10. 运行性能基准测试
cd GrpcCodeFirst.Benchmarks
dotnet run -c Release
# Expected: 生成 BenchmarkDotNet 报告
```
cd GrpcCodeFirst.Client && dotnet run
# Expected: 客户端成功调用所有 RPC 方法
```

### 最终检查清单
- [x] 所有项目可编译（无错误，无警告）
- [ ] 所有单元测试通过
- [ ] 所有集成测试通过
- [ ] 服务器可启动并响应请求
- [ ] 客户端可成功连接和调用服务
- [x] README 文档完整且清晰
- [x] 代码注释完整（XML 文档）
- [x] 代码符合 C# 最佳实践
- [x] 依赖注入配置正确
- [x] 反射服务可用（Postman 可发现）
- [x] 四种 RPC 模式都工作正常
- [x] 流式 RPC 正确实现
- [x] 错误处理完善
- [x] 日志记录完整
### 交付物清单
- [x] GrpcCodeFirst.slnx (使用 .NET 10 新的 XML 格式解决方案文件)
- [x] GrpcCodeFirst.Server/ (完整服务器项目)
- [x] GrpcCodeFirst.Client/ (完整客户端项目)
- [x] GrpcCodeFirst.Tests/ (完整测试项目)
- [x] GrpcCodeFirst.Contracts/ (共享契约项目)
- [x] GrpcCodeFirst.Benchmarks/ (性能基准测试项目) - 新增
- [x] README.md (详细文档)
- [x] .editorconfig (代码风格配置)
- [x] Dockerfile + docker-compose.yml (Docker 支持) - 新增
- [x] .dockerignore (Docker 忽略文件) - 新增
- [ ] logs/ (日志目录) - 新增
- [x] .sisyphus/evidence/ (所有验证证据)

---

## 计划完成总结

### 功能覆盖
本计划已包含 **29 个任务**，分为 5 个波浪：

**核心功能（T1-T20）**：
- ✅ 基础架构搭建
- ✅ 四种 RPC 模式完整实现
- ✅ 依赖注入和反射服务
- ✅ 单元测试和集成测试
- ✅ 详细文档

**增强功能（T21-T29）**：
- ✅ Docker 支持
- ✅ 健康检查服务
- ✅ 中间件示例
- ✅ OpenAPI/Swagger 支持
- ✅ 性能基准测试
- ✅ 配置热重载
- ✅ JWT 认证/授权
- ✅ gRPC 拦截器
- ✅ 结构化日志 (Serilog)

### 技术亮点
1. **完整的企业级示例** - 从基础到高级功能全覆盖
2. **生产就绪配置** - Docker、健康检查、日志、监控
3. **现代化技术栈** - .NET 10、Code-First gRPC、protobuf-net
4. **最佳实践** - SOLID、依赖注入、可空引用类型、XML 文档
5. **全面测试** - 单元测试 + 集成测试 + 基准测试

### 开始执行
运行 `/start-work` 开始执行此计划！
