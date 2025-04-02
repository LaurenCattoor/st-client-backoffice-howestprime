using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class Room
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("capacity")]
    public int Capacity { get; set; }
}
