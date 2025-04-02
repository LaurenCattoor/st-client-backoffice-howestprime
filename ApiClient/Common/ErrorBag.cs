using System.Text.Json.Serialization;
namespace Howestprime.Backoffice.ApiClient.Common;

public class ErrorBag() 
{
    [JsonPropertyName("errors")]
    public IList<string> Errors { get; set; } = new List<string>();

    public string GetFormattedErrors()
    {
        return string.Join(", ", Errors);
    }
}