using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class ScheduledMovieEvents
{
    [JsonPropertyName("data")]
    public List<ExtendedMovieEvent>? Data { get; set; }
}
