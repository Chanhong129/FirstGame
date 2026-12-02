using System.Text.Json;
using Microsoft.JSInterop;

namespace FirstGame.Game;

/// <summary>
/// 엔진 + 게임 루프(타이머) + 저장(localStorage)을 묶은 서비스.
/// 컴포넌트는 <see cref="Changed"/> 이벤트만 구독해서 화면을 갱신합니다.
/// </summary>
public sealed class GameService : IAsyncDisposable
{
    private const string SaveKey = "firstgame.save.v1";
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan AutoSaveInterval = TimeSpan.FromSeconds(5);

    private readonly IJSRuntime _js;
    private readonly CancellationTokenSource _cts = new();
    private DotNetObjectReference<GameService>? _self;
    private DateTime _lastTickUtc;
    private DateTime _lastSaveUtc;
    private bool _started;

    public GameEngine Engine { get; private set; } = new();

    /// <summary>화면 갱신이 필요할 때마다 발생 (초당 10회).</summary>
    public event Action? Changed;

    /// <summary>마일스톤 달성 / 오프라인 보상 등 사용자에게 보여줄 알림.</summary>
    public event Action<string>? Notice;

    /// <summary>시작 시 오프라인으로 진행된 초 (없으면 0).</summary>
    public double OfflineSeconds { get; private set; }

    public GameService(IJSRuntime js) => _js = js;

    /// <summary>저장 불러오기 → 오프라인 진행 적용 → 루프 시작. 여러 번 호출해도 한 번만 실행됩니다.</summary>
    public async Task StartAsync()
    {
        if (_started) return;
        _started = true;

        Engine = new GameEngine(await LoadAsync());
        Engine.MilestoneReached += m => Notice?.Invoke($"{m.Icon} {m.Name} 도달!  크레딧 수입 +10%");

        OfflineSeconds = Engine.ApplyOffline(DateTime.UtcNow);
        _lastTickUtc = _lastSaveUtc = DateTime.UtcNow;

        // 탭이 숨겨지거나 닫힐 때 JS 쪽에서 Save()를 호출해 줍니다.
        _self = DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("firstGameStorage.registerSaveOnHide", _self);

        _ = RunLoopAsync();
    }

    private async Task RunLoopAsync()
    {
        using var timer = new PeriodicTimer(TickInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(_cts.Token))
            {
                var now = DateTime.UtcNow;
                // 실제 경과 시간으로 계산하므로 백그라운드 탭에서 타이머가 느려져도 손해가 없습니다.
                var dt = Math.Min((now - _lastTickUtc).TotalSeconds, GameEngine.MaxOfflineSeconds);
                _lastTickUtc = now;
                Engine.Tick(dt);

                if (now - _lastSaveUtc >= AutoSaveInterval)
                {
                    _lastSaveUtc = now;
                    await SaveAsync();
                }
                Changed?.Invoke();
            }
        }
        catch (OperationCanceledException) { }
    }

    public void Click() { Engine.Click(); Changed?.Invoke(); }

    public void Buy(string id, int amount) { Engine.Buy(id, amount); Changed?.Invoke(); }

    public async Task StartNewMissionAsync()
    {
        if (Engine.StartNewMission())
        {
            Notice?.Invoke($"🚀 새 미션 #{Engine.State.Missions + 1} 시작!  영구 보너스 +{Engine.State.Missions * 25}%");
            await SaveAsync();
            Changed?.Invoke();
        }
    }

    public async Task ResetAllAsync()
    {
        Engine.Reset();
        await SaveAsync();
        Changed?.Invoke();
    }

    public void ClearOfflineMessage() => OfflineSeconds = 0;

    // ───── 저장 / 불러오기 ─────

    public async Task SaveAsync()
    {
        Engine.Stamp(DateTime.UtcNow);
        var json = JsonSerializer.Serialize(Engine.State, GameJsonContext.Default.GameState);
        await _js.InvokeVoidAsync("firstGameStorage.set", SaveKey, json);
    }

    private async Task<GameState?> LoadAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("firstGameStorage.get", SaveKey);
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize(json, GameJsonContext.Default.GameState);
        }
        catch (JsonException)
        {
            return null; // 저장 데이터가 깨졌다면 새로 시작
        }
    }

    /// <summary>JS(visibilitychange / pagehide)에서 호출됩니다.</summary>
    [JSInvokable]
    public async Task SaveFromJs() => await SaveAsync();

    public async ValueTask DisposeAsync()
    {
        await _cts.CancelAsync();
        _self?.Dispose();
        _cts.Dispose();
    }
}