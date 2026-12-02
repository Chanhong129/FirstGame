namespace FirstGame.Game;

/// <summary>여정 중간 목표. 처음 도달하면 크레딧 수입 보너스를 줍니다.</summary>
public sealed record Milestone(string Id, string Name, string Icon, double DistanceKm)
{
    /// <summary>화성까지의 거리(평균, km). 게임의 최종 목표.</summary>
    public const double MarsDistanceKm = 225_000_000;

    public static readonly IReadOnlyList<Milestone> All =
    [
        new("karman", "카르만 선 (우주의 경계)", "🌍", 100),
        new("leo",    "지구 저궤도",              "🛰️", 400),
        new("moon",   "달",                       "🌕", 384_400),
        new("belt",   "소행성 지대",              "☄️", 120_000_000),
        new("mars",   "화성",                     "🔴", MarsDistanceKm),
    ];
}