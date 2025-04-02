using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models;

public class Movies
{
    [JsonPropertyName("data")]
    public List<Movie>? Data { get; set; }
}
