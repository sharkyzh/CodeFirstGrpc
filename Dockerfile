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
