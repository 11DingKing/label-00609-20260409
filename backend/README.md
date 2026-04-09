# Backend - MusicPlayer API

基于 NAudio 的音乐播放管理 API 服务。

## 技术栈

- .NET 8
- ASP.NET Core Minimal API
- NAudio 2.2.1
- Swagger/OpenAPI

## 本地开发

```bash
cd backend
dotnet restore
dotnet run --project MusicPlayer.Api
```

服务启动后访问: http://localhost:5000/swagger

## API 端点

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/health | 健康检查 |
| GET | /api/player/status | 获取播放器状态 |
| POST | /api/player/load | 加载音频文件 |
| POST | /api/player/play | 开始/恢复播放 |
| POST | /api/player/pause | 暂停播放 |
| POST | /api/player/stop | 停止播放 |
| POST | /api/player/seek | 跳转到指定位置 |
| POST | /api/player/volume | 设置音量 |

### 请求示例

```bash
# 加载音频
curl -X POST http://localhost:8081/api/player/load \
  -H "Content-Type: application/json" \
  -d '{"filePath":"/path/to/music.mp3"}'

# 播放
curl -X POST http://localhost:8081/api/player/play

# 暂停
curl -X POST http://localhost:8081/api/player/pause

# 停止
curl -X POST http://localhost:8081/api/player/stop

# 跳转到 30 秒
curl -X POST http://localhost:8081/api/player/seek \
  -H "Content-Type: application/json" \
  -d '{"positionSeconds":30}'

# 设置音量 50%
curl -X POST http://localhost:8081/api/player/volume \
  -H "Content-Type: application/json" \
  -d '{"volume":0.5}'

# 获取状态
curl http://localhost:8081/api/player/status
```

## Docker 构建

```bash
docker build -t musicplayer-backend .
docker run -p 8080:8080 musicplayer-backend
```

## 测试

```bash
# 运行所有跨平台测试（排除 Windows 音频依赖）
docker run --rm -v "$(pwd):/app" -w /app mcr.microsoft.com/dotnet/sdk:8.0 \
  dotnet test MusicPlayer.Core.Tests \
  --filter "Category!=RequiresAudioDevice&Category!=RequiresWindowsAudio" \
  --logger "console;verbosity=detailed"

# Windows 环境可运行全部测试
dotnet test
```

测试覆盖：
- 26 个单元测试（跨平台）
- 9 个集成测试（需 Windows 音频 API）

## 注意事项

- NAudio 依赖 Windows 音频 API，完整播放功能需在 Windows 环境运行
- Docker 容器中 API 可正常运行，但实际音频播放功能受限
