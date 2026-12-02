namespace FirstGame.Game;

/// <summary>업그레이드 한 종류의 정적 정의 (이름, 가격, 효과 설명 등).</summary>
public sealed record UpgradeDefinition(
    string Id,
    string Name,
    string Icon,
    string Description,
    double BaseCost,
    double CostGrowth,
    string EffectLabel)
{
    /// <summary>현재 <paramref name="owned"/>개를 가지고 있을 때 다음 1개의 가격.</summary>
    public double CostAt(int owned) => BaseCost * Math.Pow(CostGrowth, owned);

    /// <summary>현재 <paramref name="owned"/>개에서 <paramref name="count"/>개를 연속 구매할 때 총 가격 (등비수열 합).</summary>
    public double TotalCost(int owned, int count)
    {
        if (count <= 0) return 0;
        return CostAt(owned) * (Math.Pow(CostGrowth, count) - 1) / (CostGrowth - 1);
    }
}

/// <summary>게임에 존재하는 업그레이드 목록.</summary>
public static class Upgrades
{
    public const string Solar = "solar";
    public const string Crew = "crew";
    public const string Engine = "engine";
    public const string Fuel = "fuel";
    public const string Automation = "automation";

    public static readonly IReadOnlyList<UpgradeDefinition> All =
    [
        new(Solar,      "태양광 패널", "☀️", "우주에서 전기를 모아 크레딧을 만듭니다.",        15,     1.15, "초당 크레딧 +1"),
        new(Engine,     "로켓 엔진",   "🔥", "더 강한 추진력으로 더 빨리 날아갑니다.",          40,     1.15, "속도 +8 km/s"),
        new(Crew,       "승무원",      "👩‍🚀", "일도 하고, 클릭 한 번의 힘도 키워줍니다.",       120,    1.15, "초당 크레딧 +5, 클릭 +0.5"),
        new(Fuel,       "연료 탱크",   "⛽", "연료가 늘어 모든 엔진의 추진력이 커집니다.",      600,    1.17, "엔진 효율 +20%"),
        new(Automation, "자동화 AI",   "🤖", "관제 센터를 자동화해 수입을 늘립니다.",           3000,   1.20, "크레딧 수입 +10%"),
    ];

    private static readonly Dictionary<string, UpgradeDefinition> ById = All.ToDictionary(u => u.Id);

    public static UpgradeDefinition Get(string id) => ById[id];
}