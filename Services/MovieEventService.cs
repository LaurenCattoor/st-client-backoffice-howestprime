using Howestprime.Backoffice.ApiClient;
using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.ApiClient.Models.Requests;

namespace Howestprime.Backoffice.Services;

public class MovieEventService : IMovieEventService
{
    private readonly MoviesClientApi _moviesClientApi;

    public MovieEventService(MoviesClientApi moviesClientApi)
    {
        _moviesClientApi = moviesClientApi;
    }

    public async Task<IList<ExtendedMovieEvent>> FindMovieEventsForMonthAsync(int month, int year)
    {
        var result = await _moviesClientApi.FindMovieEventsForMonth(month, year);
        if (result.IsSuccess && result.Value?.Data != null)
        {
            return result.Value.Data.ToList();
        }

        Console.WriteLine($"Failed to load movie events: {result.Error?.Title} - {result.Error?.Detail}");
        return new List<ExtendedMovieEvent>();
    }

    public async Task<IList<MovieWithEvents>> FindMovieWithEventsInTimeframeAsync(string? title = null, string? genre = null)
    {
        // Implementatie voor het ophalen van films met evenementen in een tijdsbestek
        throw new NotImplementedException();
    }

   public async Task<string> ScheduleMovieEventAsync(ScheduleMovieEventRequest eventRequest)
    {
        var result = await _moviesClientApi.ScheduleMovieEvent(eventRequest);
        if (result.IsSuccess)
        {
            return result.Value; // Retourneer het ID van het geplande evenement
        }

        Console.WriteLine($"Failed to schedule movie event: {result.Error?.Title} - {result.Error?.Detail}");
        throw new Exception("Failed to schedule movie event.");
    }

    public async Task<MovieWithEvents> FindMovieByIdWithEventsAsync(string movieId)
    {
        // Implementatie voor het ophalen van een film met evenementen op basis van ID
        throw new NotImplementedException();
    }

    public async Task<string> BookMovieEventAsync(string movieEventId, BookMovieEventRequest bookingRequest)
    {
        // Implementatie voor het boeken van een film evenement
        throw new NotImplementedException();
    }
}