using System.Text;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using Contracts.Interfaces;

namespace Data.Models.Strava
{

    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class SmoothVelocityStream : ISmoothVelocityStream
    {
        [JsonIgnore]
        public int? SmoothVelocityStreamId { get; set; }

        [JsonIgnore]
        public long StreamSetId { get; set; }

        /// <summary>
        /// The number of data points in this stream
        /// </summary>
        /// <value>The number of data points in this stream</value>
        [DataMember(Name = "original_size", EmitDefaultValue = false)]
        [JsonPropertyName("original_size")]
        public int? OriginalSize { get; set; }

        /// <summary>
        /// The level of detail (sampling) in which this stream was returned
        /// </summary>
        /// <value>The level of detail (sampling) in which this stream was returned</value>
        [DataMember(Name = "resolution", EmitDefaultValue = false)]
        [JsonPropertyName("resolution")]
        public string Resolution { get; set; }

        /// <summary>
        /// The base series used in the case the stream was downsampled
        /// </summary>
        /// <value>The base series used in the case the stream was downsampled</value>
        [DataMember(Name = "series_type", EmitDefaultValue = false)]
        [JsonPropertyName("series_type")]
        public string SeriesType { get; set; }

        /// <summary>
        /// The sequence of velocity values for this stream, in meters per second
        /// </summary>
        /// <value>The sequence of velocity values for this stream, in meters per second</value>
        [DataMember(Name = "data", EmitDefaultValue = false)]
        [JsonPropertyName("data")]
        public List<float?> Data { get; set; }


        /// <summary>
        /// Get the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SmoothVelocityStream {\n");
            sb.Append("  OriginalSize: ").Append(OriginalSize).Append("\n");
            sb.Append("  Resolution: ").Append(Resolution).Append("\n");
            sb.Append("  SeriesType: ").Append(SeriesType).Append("\n");
            sb.Append("  Data: ").Append(Data).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Get the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public string ToJson()
        {
            return System.Text.Json.JsonSerializer.Serialize(this, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        }

    }
}
