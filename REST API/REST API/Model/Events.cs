using System.Text.Json.Serialization;

namespace REST_API.Model
{
    public class Events
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("eventTitle")]
        public string EventTitle { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("venue")]
        public string Venue { get; set; }

        [JsonPropertyName("isDeleted")]
        public bool IsDeleted { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}