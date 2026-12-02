using System.Globalization;

namespace FirstGame.Game;

/// <summary>큰 숫자를 1.23K, 4.5M 처럼 짧게 표시합니다.</summary>
public static class NumberFormatter
{
    private static readonly string[] Suffixes = ["", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"];

    public static string Short(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value)) return "∞";
        if (value < 1000) return value < 10 && value != Math.Floor(value)
            ? value.ToString("0.##", CultureInfo.InvariantCulture)
            : Math.Floor(value).ToString("0", CultureInfo.InvariantCulture);

        var tier = (int)Math.Floor(Math.Log10(value) / 3);
        if (tier >= Suffixes.Length) return value.ToString("0.##e+0", CultureInfo.InvariantCulture);

        var scaled = value / Math.Pow(1000, tier);
        return scaled.ToString(scaled < 10 ? "0.00" : scaled < 100 ? "0.0" : "0", CultureInfo.InvariantCulture) + Suffixes[tier];
    }

    /// <summary>거리(km) 표기. 아주 멀어지면 천문학적 단위를 병기합니다.</summary>
    public static string Distance(double km)
        => km < 1_000_000 ? $"{km:N0} km" : $"{Short(km)} km";

    /// <summary>초 단위를 "1시간 2분" 같은 문장으로.</summary>
    public static string Duration(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, seconds));
        if (t.TotalHours >= 1) return $"{(int)t.TotalHours}시간 {t.Minutes}분";
        if (t.TotalMinutes >= 1) return $"{t.Minutes}분 {t.Seconds}초";
        return $"{t.Seconds}초";
    }
}