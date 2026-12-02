namespace FirstGame.Game;

/// <summary>
/// 게임 규칙의 핵심. UI/저장소와 무관한 순수 C# 클래스라서 단위 테스트하기도 쉽습니다.
/// </summary>
public sealed class GameEngine
{
    // ───── 밸런스 상수 (여기만 고치면 난이도가 바뀝니다) ─────
    private const int TierEvery = 20;               // 20개마다 해당 업그레이드 생산량 2배
    private const double SolarCps = 1;
    private const double CrewCps = 5;
    private const double CrewClick = 0.5;
    private const double EngineKmPerSec = 8;
    private const double FuelBonus = 0.20;
    private const double AutomationBonus = 0.10;
    private const double MissionBonus = 0.25;       // 완료한 미션 1회당 전체 +25%
    private const double MilestoneCreditBonus = 0.10; // 마일스톤 1개당 크레딧 +10%
    private const double ClickCpsShare = 0.05;      // 클릭 = 기본 + 초당 수입의 5%

    /// <summary>오프라인 진행 최대 시간 (초). 8시간.</summary>
    public const double MaxOfflineSeconds = 8 * 3600;

    public GameState State { get; private set; }

    /// <summary>마일스톤 달성 시 발생.</summary>
    public event Action<Milestone>? MilestoneReached;

    public GameEngine(GameState? state = null) => State = state ?? new GameState();

    // ───── 계산 프로퍼티 ─────

    private int Count(string id) => State.OwnedCount(id);

    /// <summary>보유 개수에 따른 2배 보너스 (20개: ×2, 40개: ×4 ...).</summary>
    private static double Tier(int owned) => Math.Pow(2, owned / TierEvery);

    /// <summary>다음 2배 보너스까지 남은 개수.</summary>
    public static int UntilNextTier(int owned) => TierEvery - owned % TierEvery;

    private double MissionMultiplier => 1 + MissionBonus * State.Missions;
    private double MilestoneMultiplier => 1 + MilestoneCreditBonus * State.ReachedMilestones.Count;

    /// <summary>크레딧 전체 배율 (미션 영구 보너스 × 마일스톤 보너스 × 자동화).</summary>
    public double CreditMultiplier =>
        MissionMultiplier * MilestoneMultiplier * (1 + AutomationBonus * Count(Upgrades.Automation));

    public double CreditsPerSecond =>
        (Count(Upgrades.Solar) * SolarCps * Tier(Count(Upgrades.Solar))
       + Count(Upgrades.Crew) * CrewCps * Tier(Count(Upgrades.Crew)))
        * CreditMultiplier;

    public double ClickPower =>
        (1 + Count(Upgrades.Crew) * CrewClick) * MissionMultiplier * MilestoneMultiplier
        + CreditsPerSecond * ClickCpsShare;

    /// <summary>현재 비행 속도 (km/s).</summary>
    public double SpeedKmPerSec =>
        Count(Upgrades.Engine) * EngineKmPerSec * Tier(Count(Upgrades.Engine))
        * (1 + FuelBonus * Count(Upgrades.Fuel))
        * MissionMultiplier;

    public bool HasArrived => State.DistanceKm >= Milestone.MarsDistanceKm;

    /// <summary>다음 마일스톤 (모두 달성했으면 null).</summary>
    public Milestone? NextMilestone =>
        Milestone.All.FirstOrDefault(m => !State.ReachedMilestones.Contains(m.Id));

    // ───── 행동 ─────

    public void Click()
    {
        var gain = ClickPower;
        AddCredits(gain);
        State.TotalClicks++;
    }

    /// <summary>시간이 <paramref name="seconds"/>초 흐른 것으로 처리합니다.</summary>
    public void Tick(double seconds)
    {
        if (seconds <= 0) return;
        AddCredits(CreditsPerSecond * seconds);
        State.DistanceKm = Math.Min(Milestone.MarsDistanceKm, State.DistanceKm + SpeedKmPerSec * seconds);
        CheckMilestones();
    }

    /// <summary>오프라인 동안 쌓인 진행을 적용하고, 실제 적용된 초를 돌려줍니다.</summary>
    public double ApplyOffline(DateTime nowUtc)
    {
        if (State.LastSavedUtcTicks <= 0) return 0;
        var elapsed = (nowUtc - new DateTime(State.LastSavedUtcTicks, DateTimeKind.Utc)).TotalSeconds;
        if (elapsed < 5) return 0;
        elapsed = Math.Min(elapsed, MaxOfflineSeconds);
        Tick(elapsed);
        return elapsed;
    }

    /// <summary>업그레이드를 최대 <paramref name="amount"/>개 구매합니다. 실제 구매 수를 반환.</summary>
    public int Buy(string id, int amount)
    {
        var def = Upgrades.Get(id);
        var bought = 0;
        while (bought < amount)
        {
            var cost = def.CostAt(Count(id));
            if (State.Credits < cost) break;
            State.Credits -= cost;
            State.Owned[id] = Count(id) + 1;
            bought++;
        }
        return bought;
    }

    /// <summary>현재 크레딧으로 살 수 있는 최대 개수.</summary>
    public int MaxAffordable(string id)
    {
        var def = Upgrades.Get(id);
        var owned = Count(id);
        var n = 0;
        var credits = State.Credits;
        var cost = def.CostAt(owned);
        while (credits >= cost && n < 10_000)
        {
            credits -= cost;
            cost *= def.CostGrowth;
            n++;
        }
        return n;
    }

    /// <summary>화성에 도착했다면 새 미션을 시작합니다. 영구 보너스만 남고 나머지는 초기화.</summary>
    public bool StartNewMission()
    {
        if (!HasArrived) return false;
        var missions = State.Missions + 1;
        var clicks = State.TotalClicks;
        var total = State.TotalCreditsEarned;
        State = new GameState { Missions = missions, TotalClicks = clicks, TotalCreditsEarned = total };
        return true;
    }

    public void Reset() => State = new GameState();

    /// <summary>저장 직전에 호출해 시각을 기록합니다.</summary>
    public void Stamp(DateTime nowUtc) => State.LastSavedUtcTicks = nowUtc.Ticks;

    // ───── 내부 ─────

    private void AddCredits(double amount)
    {
        State.Credits += amount;
        State.TotalCreditsEarned += amount;
    }

    private void CheckMilestones()
    {
        foreach (var m in Milestone.All)
        {
            if (State.DistanceKm >= m.DistanceKm && !State.ReachedMilestones.Contains(m.Id))
            {
                State.ReachedMilestones.Add(m.Id);
                MilestoneReached?.Invoke(m);
            }
        }
    }
}