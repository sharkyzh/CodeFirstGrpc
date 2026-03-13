# JWT 认证修复计划

## TL;DR

> **问题**: `GreeterService` 注释声称使用 `[Authorize]` 特性保护，但实际未应用该特性
> 
> **目标**: 添加 `[Authorize]` 特性到服务类，并实现完整的 JWT Token 获取与传递流程
> 
> **预计工作量**: 小型（5 个任务）
> **并行执行**: 否（顺序依赖）

---

## Context

### 发现的问题
在代码审查中发现 `GrpcCodeFirst.Server/Program.cs` 第 87 行注释：
```csharp
// 注册 gRPC 服务（[Authorize] 特性保护）
app.MapGrpcService<GreeterService>();
```

但实际 `GreeterService` 类**没有**应用 `[Authorize]` 特性，导致：
1. JWT 认证中间件已配置但未实际保护服务
2. 注释与代码不符，造成误导
3. 已配置的认证功能未启用

### 修复目标
1. 在 `GreeterService` 上添加 `[Authorize]` 特性
2. 创建 JWT Token 生成端点
3. 更新客户端，实现 Token 获取和传递
4. 确保认证流程完整工作

---

## Work Objectives

### 核心目标
修复 JWT 认证配置，使其真正生效，并更新客户端支持认证流程。

### 具体交付物
1. **Server**: `GreeterService` 添加 `[Authorize]` 特性
2. **Server**: 创建 `AuthService` 用于生成 JWT Token
3. **Server**: 添加 `/login` HTTP 端点获取 Token
4. **Client**: 添加 HTTP 客户端配置
5. **Client**: 实现 Token 获取和 gRPC 调用时的传递

### 定义完成标准
- [ ] `GreeterService` 类有 `[Authorize]` 特性
- [ ] 存在 `/login` 端点可获取 JWT Token
- [ ] 客户端能成功获取 Token 并调用受保护的服务
- [ ] `dotnet test` 通过（单元测试）
- [ ] 无构建警告

---

## Verification Strategy

### 测试策略
- **单元测试**: 验证现有测试仍通过
- **集成测试**: 验证认证流程工作
- **手动验证**: 启动服务器和客户端，观察认证流程

### QA 场景
1. **未认证访问失败**: 无 Token 调用服务应返回 401
2. **认证后访问成功**: 携带有效 Token 调用服务应成功
3. **Token 获取**: 调用 `/login` 应返回有效 JWT

---

## Execution Strategy

### 执行顺序（串行）

```
Wave 1: Server 修复
├── T1: 添加 [Authorize] 到 GreeterService
├── T2: 创建 AuthService 生成 JWT Token
└── T3: 添加 /login HTTP 端点

Wave 2: Client 更新
├── T4: 更新 GrpcClientWorker 添加 Token 获取
└── T5: 配置 gRPC 通道传递 Token

Wave 3: 验证
└── T6: 运行测试并验证
```

---

## TODOs

- [ ] **1. 添加 [Authorize] 特性到 GreeterService**

  **What to do**:
  - 添加 `using Microsoft.AspNetCore.Authorization;`
  - 在 `GreeterService` 类上添加 `[Authorize]` 特性
  
  **File**: `GrpcCodeFirst.Server/Services/GreeterService.cs`
  
  **Acceptance Criteria**:
  - [ ] `[Authorize]` 特性存在于类定义
  - [ ] `dotnet build` 成功

- [ ] **2. 创建 AuthService 生成 JWT Token**

  **What to do**:
  - 创建 `AuthService.cs`
  - 实现 `GenerateToken(string userName)` 方法
  - 使用与 Program.cs 相同的密钥和配置
  
  **File**: `GrpcCodeFirst.Server/Services/AuthService.cs`
  
  **Acceptance Criteria**:
  - [ ] AuthService 可生成有效 JWT Token
  - [ ] Token 包含用户名和过期时间

- [ ] **3. 添加 /login HTTP 端点**

  **What to do**:
  - 在 `Program.cs` 中注册 `AuthService`
  - 添加 `MapPost("/login", ...)` 端点
  - 创建 LoginRequest/LoginResponse 类型
  
  **File**: `GrpcCodeFirst.Server/Program.cs`
  
  **Acceptance Criteria**:
  - [ ] POST /login 返回 JWT Token
  - [ ] 端点位于 MapGrpcService 之前

- [ ] **4. 更新客户端获取 Token**

  **What to do**:
  - 在 `GrpcClientWorker` 中添加 HTTP 客户端
  - 实现 `GetTokenAsync()` 方法调用 `/login`
  - 解析返回的 Token
  
  **File**: `GrpcCodeFirst.Client/GrpcClientWorker.cs`
  
  **Acceptance Criteria**:
  - [ ] 客户端能成功获取 Token
  - [ ] 使用 HttpClient 调用 /login

- [ ] **5. 配置 gRPC 通道传递 Token**

  **What to do**:
  - 修改 GrpcChannel 创建，添加 CallCredentials
  - 使用 `CallCredentials.FromInterceptor` 添加 Authorization header
  - 在每次 gRPC 调用时自动附加 Token
  
  **File**: `GrpcCodeFirst.Client/GrpcClientWorker.cs`
  
  **Acceptance Criteria**:
  - [ ] gRPC 调用携带 Authorization header
  - [ ] 服务调用成功（200）而非 401

- [ ] **6. 验证和测试**

  **What to do**:
  - 运行 `dotnet build`
  - 运行 `dotnet test`
  - 手动测试：启动服务器和客户端
  
  **Acceptance Criteria**:
  - [ ] 构建无错误
  - [ ] 单元测试通过
  - [ ] 客户端成功调用受保护的服务

---

## Commit Strategy

| 任务 | 消息 | 文件 |
|------|------|------|
| T1 | `fix: 添加 [Authorize] 特性到 GreeterService` | GreeterService.cs |
| T2 | `feat: 创建 AuthService 生成 JWT Token` | AuthService.cs |
| T3 | `feat: 添加 /login 端点获取 Token` | Program.cs |
| T4-T5 | `feat: 更新客户端支持 JWT 认证` | GrpcClientWorker.cs |
| T6 | `test: 验证 JWT 认证流程` | - |

---

## Success Criteria

### 验证命令
```bash
# 1. 构建
dotnet build

# 2. 测试
dotnet test

# 3. 手动验证（两个终端）
# 终端 1:
cd GrpcCodeFirst.Server && dotnet run

# 终端 2:
cd GrpcCodeFirst.Client && dotnet run
# 预期: 客户端成功调用服务，无 401 错误
```

### 最终检查清单
- [ ] GreeterService 有 [Authorize] 特性
- [ ] /login 端点可获取 Token
- [ ] 客户端携带 Token 调用服务成功
- [ ] 无 Token 调用返回 401
- [ ] 构建无错误
- [ ] 单元测试通过
