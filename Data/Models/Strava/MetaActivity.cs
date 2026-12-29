using System.Text;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Data.Models.Strava
{

    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class MetaActivity
    {
        /// <summary>
        /// The unique identifier of the activity
        /// </summary>
        /// <value>The unique identifier of the activity</value>
        [DataMember(Name = "id", EmitDefaultValue = false)]
        [JsonPropertyName("id")]
        public long? Id { get; set; }


        /// <summary>
        /// Get the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class MetaActivity {\n");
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
