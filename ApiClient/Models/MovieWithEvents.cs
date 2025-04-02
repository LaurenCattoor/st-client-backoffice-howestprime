using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class MovieWithEvents : Movie
{
    [JsonPropertyName("events")]
    public List<MovieEvent>? Events { get; set; }
}
