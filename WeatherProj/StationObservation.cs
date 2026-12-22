using System;

namespace WeatherProj
{
    /// <summary>單一測站的觀測資料；數值為 null 代表該項缺測。</summary>
    internal sealed class StationObservation
    {
        public string StationId { get; set; }
        public string StationName { get; set; }
        public string County { get; set; }
        public string Town { get; set; }
        public double? Altitude { get; set; }
        public DateTimeOffset ObsTime { get; set; }
        public double? Temperature { get; set; }
        public double? DailyHigh { get; set; }
        public double? DailyLow { get; set; }
        public double? Humidity { get; set; }
        public string Weather { get; set; }
    }
}
