using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class ExtendedMovieEvent
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    
    [JsonPropertyName("room")]
    public Room? Room { get; set; }
    
    [JsonPropertyName("time")]
    public DateTime Time { get; set; }
    
    [JsonPropertyName("movie")]
    public Movie? Movie { get; set; }
    
    [JsonPropertyName("capacity")]
    public int? Capacity { get; set; }
}
