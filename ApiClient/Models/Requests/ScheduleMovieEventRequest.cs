using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models.Requests;

public class ScheduleMovieEventRequest
{
    [JsonPropertyName("movieId")]
    public Guid MovieId { get; set; }
    
    [JsonPropertyName("roomId")]
    public Guid RoomId { get; set; }
    
    [JsonPropertyName("startDate")]
    public DateTime StartDate { get; set; }
}
