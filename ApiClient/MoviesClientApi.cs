using System.Net;
using System.Text;
using System.Text.Json;
using Howestprime.Backoffice.ApiClient.Common;
using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.ApiClient.Models.Requests;

namespace Howestprime.Backoffice.ApiClient;

public class MoviesClientApi
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public MoviesClientApi(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    #region Movies

    public async Task<Result<Movies>> GetMovies(string? title = null, string? genre = null, string? userRole = null)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(title))
            queryParams.Add($"Title={WebUtility.UrlEncode(title)}");
            
        if (!string.IsNullOrEmpty(genre))
            queryParams.Add($"Genre={WebUtility.UrlEncode(genre)}");

        var url = "api/movies";
        if (queryParams.Count > 0)
            url += "?" + string.Join("&", queryParams);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (!string.IsNullOrEmpty(userRole))
            request.Headers.Add("x-user-role", userRole);

        return await SendRequestAsync<Movies>(request);
    }

    public async Task<Result<Movie>> GetMovieById(string id)
    {
        if (string.IsNullOrEmpty(id))
            return Result.Failure<Movie>(new ProblemDetails { Title = "Invalid Id", Detail = "Movie Id cannot be empty" });

        var url = $"api/movies/{WebUtility.UrlEncode(id)}";
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        return await SendRequestAsync<Movie>(request);
    }

    public async Task<Result<string>> RegisterMovie(RegisterMovieRequest movieRequest)
    {
        var url = "api/movies";
        var content = new StringContent(
            JsonSerializer.Serialize(movieRequest, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };

        var result = await SendRequestAsync(request);
        if (result.IsFailure)
            return Result.Failure<string>(result.Error!);

        var locationHeader = result.Value.Headers.Location?.ToString();
        return !string.IsNullOrEmpty(locationHeader) 
            ? Result.Success(locationHeader) 
            : Result.Failure<string>(new ProblemDetails { Title = "Missing Location Header" });
    }

    #endregion

    #region Movie Events

    public async Task<Result<MoviesWithEvents>> FindMovieWithEventsInTimeframe(string? title = null, string? genre = null)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(title))
            queryParams.Add($"Title={WebUtility.UrlEncode(title)}");
            
        if (!string.IsNullOrEmpty(genre))
            queryParams.Add($"Genre={WebUtility.UrlEncode(genre)}");

        var url = "api/movie-events";
        if (queryParams.Count > 0)
            url += "?" + string.Join("&", queryParams);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        return await SendRequestAsync<MoviesWithEvents>(request);
    }

    public async Task<Result<string>> ScheduleMovieEvent(ScheduleMovieEventRequest eventRequest)
    {
        var url = "api/movie-events";
        var content = new StringContent(
            JsonSerializer.Serialize(eventRequest, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };

        var result = await SendRequestAsync(request);
        if (result.IsFailure)
            return Result.Failure<string>(result.Error!);

        var locationHeader = result.Value.Headers.Location?.ToString();
        return !string.IsNullOrEmpty(locationHeader) 
            ? Result.Success(locationHeader) 
            : Result.Failure<string>(new ProblemDetails { Title = "Missing Location Header" });
    }

    public async Task<Result<MovieWithEvents>> FindMovieByIdWithEvents(string movieId)
    {
        if (string.IsNullOrEmpty(movieId))
            return Result.Failure<MovieWithEvents>(new ProblemDetails { Title = "Invalid Id", Detail = "Movie Id cannot be empty" });

        var url = $"api/movie-events/movie?movieId={WebUtility.UrlEncode(movieId)}";
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        return await SendRequestAsync<MovieWithEvents>(request);
    }

    public async Task<Result<ScheduledMovieEvents>> FindMovieEventsForMonth(int month, int year)
    {
        if (month < 1 || month > 12)
            return Result.Failure<ScheduledMovieEvents>(new ProblemDetails { Title = "Invalid Month", Detail = "Month must be between 1 and 12" });

        if (year < 1900 || year > 2100)
            return Result.Failure<ScheduledMovieEvents>(new ProblemDetails { Title = "Invalid Year", Detail = "Year must be between 1900 and 2100" });

        var url = $"api/movie-events/monthly?month={month}&year={year}";
        Console.WriteLine($"Request URL: {_httpClient.BaseAddress}{url}");
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        Console.WriteLine($"Requesting movie events for month: {month}, year: {year}");
        Console.WriteLine($"Request URL: {_httpClient.BaseAddress}{url}");

        return await SendRequestAsync<ScheduledMovieEvents>(request);
    }

    public async Task<Result<string>> BookMovieEvent(string movieEventId, BookMovieEventRequest bookingRequest)
    {
        if (string.IsNullOrEmpty(movieEventId))
            return Result.Failure<string>(new ProblemDetails { Title = "Invalid Id", Detail = "Movie Event Id cannot be empty" });

        var url = $"api/movie-events/{WebUtility.UrlEncode(movieEventId)}/bookings";
        var content = new StringContent(
            JsonSerializer.Serialize(bookingRequest, _jsonOptions),
            Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = content
        };

        var result = await SendRequestAsync(request);
        if (result.IsFailure)
            return Result.Failure<string>(result.Error!);

        var locationHeader = result.Value.Headers.Location?.ToString();
        return !string.IsNullOrEmpty(locationHeader) 
            ? Result.Success(locationHeader) 
            : Result.Failure<string>(new ProblemDetails { Title = "Missing Location Header" });
    }

    #endregion

    #region Private Helpers

    private async Task<Result<T>> SendRequestAsync<T>(HttpRequestMessage request)
    {
        try
        {
            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStreamAsync();
                var result = await JsonSerializer.DeserializeAsync<T>(content, _jsonOptions);
                return result != null 
                    ? Result.Success(result) 
                    : Result.Failure<T>(new ProblemDetails { Title = "Deserialization Error" });
            }
            else
            {
                var error = await DeserializeProblemDetailsAsync(response);
                return Result.Failure<T>(error);
            }
        }
        catch (Exception ex)
        {
            return Result.Failure<T>(new ProblemDetails 
            { 
                Title = "Client Error", 
                Detail = ex.Message,
                Status = 500
            });
        }
    }

    private async Task<Result<HttpResponseMessage>> SendRequestAsync(HttpRequestMessage request)
    {
        try
        {
            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                return Result.Success(response);
            }
            else
            {
                var error = await DeserializeProblemDetailsAsync(response);
                return Result.Failure<HttpResponseMessage>(error);
            }
        }
        catch (Exception ex)
        {
            return Result.Failure<HttpResponseMessage>(new ProblemDetails 
            { 
                Title = "Client Error", 
                Detail = ex.Message,
                Status = 500
            });
        }
    }

    private async Task<ProblemDetails> DeserializeProblemDetailsAsync(HttpResponseMessage response)
    {
        try
        {
            string contentString = await response.Content.ReadAsStringAsync();
            
            if (!string.IsNullOrEmpty(contentString))
            {
                var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(contentString, _jsonOptions);
                if (problemDetails != null)
                {
                    return problemDetails;
                }
            }
            
            // If we reach here, we couldn't extract a ProblemDetails object
            return new ProblemDetails
            {
                Status = (int)response.StatusCode,
                Title = response.StatusCode.ToString(),
                Detail = "Could not extract error details from response"
            };
        }
        catch
        {
            // If we encounter an exception, we still need to return something
            return new ProblemDetails
            {
                Status = (int)response.StatusCode,
                Title = response.StatusCode.ToString(),
                Detail = "Failed to process error response"
            };
        }
    }

    #endregion
}
