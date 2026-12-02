using System.Text.Json.Serialization;

namespace FirstGame.Game;

/// <summary>저장/불러오기 대상이 되는 순수 데이터. 로직은 <see cref="GameEngine"/>에 있습니다.</summary>
public sealed class GameState
{
    public double Credits { get; set; }
    public double TotalCreditsEarned { get; set; }
    public double DistanceKm { get; set; }
    public long TotalClicks { get; set; }

    /// <summary>업그레이드 Id → 보유 개수.</summary>
    public Dictionary<string, int> Owned { get; set; } = new();

    /// <summary>이번 미션에서 달성한 마일스톤 Id 목록.</summary>
    public List<string> ReachedMilestones { get; set; } = new();

    /// <summary>화성에 도착해 새 미션을 시작한 횟수. 많을수록 영구 보너스가 큽니다.</summary>
    public int Missions { get; set; }

    /// <summary>마지막 저장 시각 (UTC Ticks). 오프라인 진행 계산에 사용합니다.</summary>
    public long LastSavedUtcTicks { get; set; }

    public int OwnedCount(string id) => Owned.TryGetValue(id, out var n) ? n : 0;
}

/// <summary>System.Text.Json 소스 생성기 컨텍스트 (트리밍/AOT 환경에서도 안전).</summary>
[JsonSerializable(typeof(GameState))]
internal sealed partial class GameJsonContext : JsonSerializerContext;