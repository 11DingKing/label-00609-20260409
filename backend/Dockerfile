# 使用跨平台基础镜像 (支持 ARM64 和 AMD64)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 复制项目文件并还原依赖
COPY MusicPlayer.Core/MusicPlayer.Core.csproj MusicPlayer.Core/
COPY MusicPlayer.Api/MusicPlayer.Api.csproj MusicPlayer.Api/
RUN dotnet restore MusicPlayer.Api/MusicPlayer.Api.csproj

# 复制源代码并构建
COPY . .
RUN dotnet publish MusicPlayer.Api/MusicPlayer.Api.csproj -c Release -o /app/publish

# 运行时镜像 (跨平台)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "MusicPlayer.Api.dll"]
