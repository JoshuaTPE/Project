using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace WeatherProj
{
    /// <summary>一次更新的結果；部分資料集失敗時 Warnings 會有說明。</summary>
    internal sealed class FetchResult
    {
        public List<StationObservation> Observations { get; } = new List<StationObservation>();
        public List<string> Warnings { get; } = new List<string>();
    }

    /// <summary>
    /// 讀取中央氣象署開放資料的現在天氣觀測。
    /// 使用氣象署公開的資料檔，不需要申請授權碼。
    /// </summary>
    internal sealed class CwaClient : IDisposable
    {
        private const string BaseUrl =
            "https://cwaopendata.s3.ap-northeast-1.amazonaws.com/Observation/";

        // O-A0003-001：約每 10 分鐘更新；O-A0001-001：每小時更新、測站較多，用來補足前者
        private static readonly string[] Datasets = { "O-A0003-001", "O-A0001-001" };

        private readonly HttpClient _http;

        public CwaClient()
        {
            _http = new HttpClient(new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            })
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        /// <summary>下載所有資料集；全部失敗時才丟出例外。</summary>
        public async Task<FetchResult> FetchAsync()
        {
            var tasks = Datasets
                .Select(id => Task.Run(() => FetchDatasetAsync(id)))
                .ToArray();

            var result = new FetchResult();
            for (int i = 0; i < tasks.Length; i++)
            {
                try
                {
                    result.Observations.AddRange(await tasks[i]);
                }
                catch (Exception ex)
                {
                    result.Warnings.Add(Datasets[i] + "：" + Describe(ex));
                }
            }

            if (result.Observations.Count == 0)
                throw new InvalidOperationException(string.Join("；", result.Warnings));

            return result;
        }

        private async Task<List<StationObservation>> FetchDatasetAsync(string datasetId)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, BaseUrl + datasetId + ".json"))
            {
                request.Headers.TryAddWithoutValidation("Cache-Control", "no-cache");
                using (var response = await _http.SendAsync(request).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    byte[] bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    return Parse(Encoding.UTF8.GetString(bytes));
                }
            }
        }

        internal static List<StationObservation> Parse(string json)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            object root = serializer.DeserializeObject(json.TrimStart('\uFEFF'));

            var stations = Get(root, "cwaopendata", "dataset", "Station") as object[];
            if (stations == null || stations.Length == 0)
                throw new FormatException("資料格式不符，找不到測站資料");

            var list = new List<StationObservation>();
            foreach (object s in stations)
            {
                DateTimeOffset obsTime;
                if (!DateTimeOffset.TryParse(Text(s, "ObsTime", "DateTime"),
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out obsTime))
                    continue;

                list.Add(new StationObservation
                {
                    StationId = Text(s, "StationId"),
                    StationName = Text(s, "StationName"),
                    County = Text(s, "GeoInfo", "CountyName"),
                    Town = Text(s, "GeoInfo", "TownName"),
                    Altitude = Number(s, "GeoInfo", "StationAltitude"),
                    ObsTime = obsTime,
                    Temperature = Number(s, "WeatherElement", "AirTemperature"),
                    DailyHigh = Number(s, "WeatherElement", "DailyExtreme", "DailyHigh",
                        "TemperatureInfo", "AirTemperature"),
                    DailyLow = Number(s, "WeatherElement", "DailyExtreme", "DailyLow",
                        "TemperatureInfo", "AirTemperature"),
                    Humidity = Number(s, "WeatherElement", "RelativeHumidity"),
                    Weather = WeatherText(Text(s, "WeatherElement", "Weather"))
                });
            }
            return list;
        }

        private static object Get(object node, params string[] path)
        {
            foreach (string key in path)
            {
                var dict = node as Dictionary<string, object>;
                if (dict == null || !dict.TryGetValue(key, out node))
                    return null;
            }
            return node;
        }

        private static string Text(object node, params string[] path)
        {
            return Convert.ToString(Get(node, path), CultureInfo.InvariantCulture);
        }

        // 氣象署以 -99、-990 等負值表示缺測；本程式用到的欄位都不可能低於 -90
        private static double? Number(object node, params string[] path)
        {
            double value;
            if (double.TryParse(Text(node, path), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && value > -90)
                return value;
            return null;
        }

        private static string WeatherText(string text)
        {
            return string.IsNullOrWhiteSpace(text) || text.StartsWith("-99") ? null : text;
        }

        private static string Describe(Exception ex)
        {
            if (ex is TaskCanceledException)
                return "連線逾時";
            return ex.GetBaseException().Message;
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }
}
