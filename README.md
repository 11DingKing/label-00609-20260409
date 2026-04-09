# MusicPlayer

基于 NAudio 的音乐播放管理系统。

## How to Run

```bash
# 使用 Docker Compose 启动所有服务
docker-compose up --build -d

# 查看服务状态
docker-compose ps

# 查看日志
docker-compose logs -f

# 停止服务
docker-compose down
```

## Services

| 服务 | 端口 | 说明 |
|------|------|------|
| backend | 8081 | 音乐播放 API 服务 |

## 测试账号

本项目为 API 服务，无需登录账号。

## 题目内容

基于 NAudio 的音乐播放管理类库，面向后端/服务端项目。

---

## 访问地址

- Backend API: http://localhost:8081
- Swagger UI: http://localhost:8081/swagger

## 项目结构

```
.
├── backend/                    # 后端服务
│   ├── MusicPlayer.Api/        # Web API 项目
│   ├── MusicPlayer.Core/       # 核心类库
│   ├── MusicPlayer.Core.Tests/ # 单元测试
│   ├── Dockerfile
│   └── README.md
├── docker-compose.yml
├── .gitignore
└── README.md
```

## 技术栈

- .NET 8
- ASP.NET Core Minimal API
- NAudio 2.2.1
- Docker (跨平台镜像，支持 ARM64/AMD64)

## 本地开发

```bash
# 后端开发
cd backend
dotnet restore
dotnet run --project MusicPlayer.Api

# 运行测试（跨平台，使用 Docker）
docker run --rm -v "$(pwd)/backend:/app" -w /app mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test MusicPlayer.Core.Tests \
  --filter "Category!=RequiresAudioDevice&Category!=RequiresWindowsAudio" \
  --logger "console;verbosity=detailed"

# Windows 环境可运行全部测试
cd backend && dotnet test
```

## 测试说明

| 类型 | 数量 | 说明 |
|------|------|------|
| 单元测试 | 26 | 跨平台，可在 Docker 中运行 |
| 集成测试 | 9 | 需要 Windows 音频 API (winmm.dll) |

## 注意事项

- NAudio 依赖 Windows 音频 API，完整播放功能需在 Windows 环境运行
- Docker 容器中 API 可正常运行，但实际音频播放功能受限
