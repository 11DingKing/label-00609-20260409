using MusicPlayer.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "MusicPlayer API", Version = "v1" });
});
builder.Services.AddSingleton<IMusicPlaybackManager, MusicPlaybackManager>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"));

// Health Check
app.MapGet("/api/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow })
    .WithName("HealthCheck")
    .WithTags("Health")
    .WithDescription("健康检查接口");

// 获取播放器状态
app.MapGet("/api/player/status", (IMusicPlaybackManager player) => new
{
    State = player.State.ToString(),
    CurrentFile = player.CurrentFilePath,
    CurrentPosition = player.CurrentPosition.ToString(@"hh\:mm\:ss\.fff"),
    TotalDuration = player.TotalDuration.ToString(@"hh\:mm\:ss\.fff"),
    Volume = player.Volume
})
.WithName("GetPlayerStatus")
.WithTags("Player")
.WithDescription("获取当前播放器状态、进度、音量等信息");

// 加载音频文件
app.MapPost("/api/player/load", (LoadRequest request, IMusicPlaybackManager player) =>
{
    try
    {
        player.Load(request.FilePath);
        return Results.Ok(new
        {
            Success = true,
            Message = "音频加载成功",
            FilePath = player.CurrentFilePath,
            TotalDuration = player.TotalDuration.ToString(@"hh\:mm\:ss\.fff")
        });
    }
    catch (FileNotFoundException ex)
    {
        return Results.NotFound(new { Success = false, Message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Success = false, Message = ex.Message });
    }
})
.WithName("LoadAudio")
.WithTags("Player")
.WithDescription("加载音频文件，支持 WAV、MP3 等格式");

// 播放
app.MapPost("/api/player/play", (IMusicPlaybackManager player) =>
{
    try
    {
        player.Play();
        return Results.Ok(new { Success = true, Message = "开始播放", State = player.State.ToString() });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { Success = false, Message = ex.Message });
    }
})
.WithName("Play")
.WithTags("Player")
.WithDescription("开始或恢复播放");

// 暂停
app.MapPost("/api/player/pause", (IMusicPlaybackManager player) =>
{
    player.Pause();
    return Results.Ok(new { Success = true, Message = "已暂停", State = player.State.ToString() });
})
.WithName("Pause")
.WithTags("Player")
.WithDescription("暂停播放");

// 停止
app.MapPost("/api/player/stop", (IMusicPlaybackManager player) =>
{
    player.Stop();
    return Results.Ok(new { Success = true, Message = "已停止", State = player.State.ToString() });
})
.WithName("Stop")
.WithTags("Player")
.WithDescription("停止播放");

// 跳转
app.MapPost("/api/player/seek", (SeekRequest request, IMusicPlaybackManager player) =>
{
    var position = TimeSpan.FromSeconds(request.PositionSeconds);
    player.Seek(position);
    return Results.Ok(new
    {
        Success = true,
        Message = "跳转成功",
        CurrentPosition = player.CurrentPosition.ToString(@"hh\:mm\:ss\.fff")
    });
})
.WithName("Seek")
.WithTags("Player")
.WithDescription("跳转到指定位置（秒）");

// 设置音量
app.MapPost("/api/player/volume", (VolumeRequest request, IMusicPlaybackManager player) =>
{
    player.Volume = request.Volume;
    return Results.Ok(new { Success = true, Volume = player.Volume });
})
.WithName("SetVolume")
.WithTags("Player")
.WithDescription("设置音量（0.0 ~ 1.0）");

app.Run();

// Request DTOs
record LoadRequest(string FilePath);
record SeekRequest(double PositionSeconds);
record VolumeRequest(float Volume);
