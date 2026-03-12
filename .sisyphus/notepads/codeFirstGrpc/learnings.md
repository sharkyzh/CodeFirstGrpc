## 共享消息契约实现

### 成功的模式

1. **记录类型 + 属性语法**
   - 使用 record 记录类型配合 init-only 属性
   - 避免在主构造函数中使用 param 标签（不适用于 init-only 属性）

2. **XML 文档注释**
   - 记录类型本身使用 `<summary>` 
   - 属性使用 `<summary>` 而非 `<param>`
   - 启用 `GenerateDocumentationFile` 后编译通过

3. **protobuf-net 属性**
   - `[ProtoContract]` 标记记录类型
   - `[ProtoMember(n)]` 标记每个字段，n 为唯一序号

### 创建的消息类型

| 类型 | 用途 | 字段 |
|------|------|------|
| HelloRequest | 一元 RPC 请求 | Name |
| HelloReply | 一元 RPC 响应 | Message |
| TimeTick | 服务器流式响应 | Timestamp, TickNumber |
| NumberSequence | 客户端流式请求 | Value |
| SumResult | 客户端流式响应 | Sum, Count |
| ChatMessage | 双向流式消息 | UserName, Content, Timestamp |
