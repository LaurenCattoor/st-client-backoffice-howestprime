using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Howestprime.Backoffice.ApiClient.Models.Requests;

public class RegisterMovieRequest
{
    [JsonPropertyName("title")]
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("year")]
    [Required(ErrorMessage = "Release year is required")]
    [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100")]
    public int Year { get; set; }
    
    [JsonPropertyName("duration")]
    [Required(ErrorMessage = "Duration is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0")]
    public int Duration { get; set; }
    
    [JsonPropertyName("genre")]
    [Required(ErrorMessage = "Genre is required")]
    public string Genre { get; set; } = string.Empty;
    
    [JsonPropertyName("actors")]
    public string Actors { get; set; } = string.Empty;
    
    [JsonPropertyName("ageRating")]
    [Range(0, 18, ErrorMessage = "Age rating must be between 0 and 18")]
    public int AgeRating { get; set; }
    
    [JsonPropertyName("posterUrl")]
    public string PosterUrl { get; set; } = string.Empty;
}
