using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class MoviesWithEvents
{
    [JsonPropertyName("data")]
    public List<MovieWithEvents>? Data { get; set; }
}
