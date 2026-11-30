using Newtonsoft.Json;
using System.Runtime.InteropServices.Marshalling;

namespace Zabbix.Entities
{
    public class History : BaseEntity
    {
    }
    //TODO?
    public class HistoryBase : History
    {
        [JsonProperty("clock")]
        public long? Clock { get; set; }

        [JsonProperty("itemid")]
        public string? ItemId { get; set; }

        [JsonProperty("ns")]
        public int? Ns { get; set; }

        [JsonProperty("value")]
        public string? Value { get; set; }
    }

    public class FloatHistory : HistoryBase
    {
        public static int DataType = 0;

        [JsonProperty("value")]
        public float? FloatValue { get; set; }
    }

    public class IntegerHistory : HistoryBase
    {
        public static int DataType = 3;

        [JsonProperty("value")]
        public int? IntegerValue { get; set; }
    }

    public class StringHistory : HistoryBase
    {
        public static int DataType = 1;
        
    }

    public class TextHistory : HistoryBase
    {
        public static int DataType = 4;

        [JsonProperty("id")]
        public override string? EntityId { get; set; }
    }

    public class LogHistory : HistoryBase
    {
        public static int DataType = 2;

        [JsonProperty("id")]
        public override string? EntityId { get; set; }

        [JsonProperty("logeventid")]
        public int? LogEventId { get; set; }

        [JsonProperty("severity")]
        public int? Severity { get; set; }

        [JsonProperty("source")]
        public string? Source { get; set; }

        [JsonProperty("timestamp")]
        public long? Timestamp { get; set; }
    }

}
