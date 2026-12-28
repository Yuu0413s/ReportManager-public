namespace ReportManager.Api;

public static class JapanTime
{
    private static readonly TimeSpan OffsetFromUtc = TimeSpan.FromHours(9);

    // FindSystemTimeZoneById("Asia/Tokyo") を使わないのは、Mac と Windows でタイムゾーンの名前の扱いが
    // 同じか確かめられていないため。日本には夏時間が無いので、UTC に 9 時間を足せばどちらでも同じ結果になる。
    // DateTime.Now を使わないのは、サーバーのタイムゾーンの設定（UTC で動くなど）に左右されるため
    public static DateTime Now(TimeProvider timeProvider) =>
        timeProvider.GetUtcNow().ToOffset(OffsetFromUtc).DateTime;
}