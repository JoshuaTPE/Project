using System;
using System.Collections.Generic;
using System.Linq;

namespace WeatherProj
{
    /// <summary>一個縣市與它的代表測站。</summary>
    internal sealed class County
    {
        public County(string name, string stationId)
        {
            Name = name;
            StationId = stationId;
        }

        public string Name { get; }
        public string StationId { get; }
    }

    /// <summary>
    /// 22 縣市清單。代表站優先選縣市政府所在地附近的平地測站，
    /// 避免以玉山、阿里山等高山站代表整個縣。
    /// </summary>
    internal static class CountyCatalog
    {
        /// <summary>超過這個時間未更新的觀測不採用。</summary>
        private static readonly TimeSpan MaxAge = TimeSpan.FromHours(3);

        /// <summary>行政上屬高雄市但遠離本島的測站（東沙島、南沙島），不可作為備用站。</summary>
        private static readonly string[] RemoteStations = { "468100", "469020" };

        public static readonly IReadOnlyList<County> All = new[]
        {
            new County("基隆市", "466940"), // 基隆
            new County("臺北市", "466920"), // 臺北
            new County("新北市", "C0AJ80"), // 板橋
            new County("桃園市", "C2C480"), // 桃園
            new County("新竹市", "C0D660"), // 新竹市東區
            new County("新竹縣", "467571"), // 新竹（竹北）
            new County("苗栗縣", "C0E750"), // 苗栗
            new County("臺中市", "467490"), // 臺中
            new County("彰化縣", "A0G720"), // 彰師大
            new County("南投縣", "C0I460"), // 南投
            new County("雲林縣", "C0K400"), // 斗六
            new County("嘉義市", "467480"), // 嘉義
            new County("嘉義縣", "C0M680"), // 太保
            new County("臺南市", "467410"), // 臺南
            new County("高雄市", "467441"), // 高雄
            new County("屏東縣", "C2R170"), // 屏東
            new County("宜蘭縣", "467080"), // 宜蘭
            new County("花蓮縣", "466990"), // 花蓮
            new County("臺東縣", "467660"), // 臺東
            new County("澎湖縣", "467350"), // 澎湖
            new County("金門縣", "467110"), // 金門
            new County("連江縣", "467990"), // 馬祖
        };

        /// <summary>
        /// 取得縣市的觀測：先用代表站，代表站缺測時改用同縣市海拔最低的有效測站；
        /// 都沒有則回傳 null。
        /// </summary>
        public static StationObservation Pick(
            County county, IEnumerable<StationObservation> observations, DateTimeOffset now)
        {
            return observations
                .Where(o => o.County == county.Name
                            && o.Temperature.HasValue
                            && !RemoteStations.Contains(o.StationId)
                            && now - o.ObsTime <= MaxAge)
                .OrderBy(o => o.StationId == county.StationId ? 0 : 1)
                .ThenBy(o => o.Altitude ?? double.MaxValue)
                .ThenByDescending(o => o.ObsTime)
                .FirstOrDefault();
        }
    }
}
