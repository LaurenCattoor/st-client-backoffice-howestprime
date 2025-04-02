using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models.Requests;

public class BookMovieEventRequest
{
    [JsonPropertyName("standardVisitors")]
    public int StandardVisitors { get; set; }
    
    [JsonPropertyName("discountVisitors")]
    public int DiscountVisitors { get; set; }
}
