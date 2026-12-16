using System.Dynamic;
using System.Text.Json.Serialization;

//Make this as a record for json use
public record Card
{
    //In json add number of copies
    [JsonPropertyName("id")]
    public int? card_id { get; set; }
    [JsonPropertyName("type")]
    public string? card_type { get; set; }
    [JsonPropertyName("sub_type")]
    public string? card_sub_type { get; set; }
    [JsonPropertyName("cost")]
    public int? card_cost { get; set; }
    [JsonPropertyName("util")]
    public int? card_utility { get; set; }
    [JsonPropertyName("damage")]
    public int? card_damage { get; set; }
    [JsonPropertyName("sustain")]
    public int? card_sustain { get; set; }
    [JsonPropertyName("effect")]
    public string? card_effect { get; set; }
    [JsonPropertyName("status_effect")]
    public string? card_status_effect { get; set; }
    [JsonPropertyName("prio")]
    public int? card_priority { get; set; }
    [JsonPropertyName("copies")]
    public int card_copies { get; set; }

}