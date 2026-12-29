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
    public class MetaAthlete : IMetaAthlete
    {
        /// <summary>
        /// The unique identifier of the athlete
        /// </summary>
        /// <value>The unique identifier of the athlete</value>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [DataMember(Name = "id_str", EmitDefaultValue = false)]
        [JsonPropertyName("id_str")]
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string? IdStr { get; set; }

        [JsonIgnore]
        public ICollection<DetailedActivity> Activities { get; set; }


        /// <summary>
        /// Get the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class MetaAthlete {\n");
            sb.Append("  Id: ").Append(Id).Append("\n");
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
