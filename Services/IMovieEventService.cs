using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.ApiClient.Models.Requests;

namespace Howestprime.Backoffice.Services;

public interface IMovieEventService
{
    Task<IList<MovieWithEvents>> FindMovieWithEventsInTimeframeAsync(string? title = null, string? genre = null);
    Task<string> ScheduleMovieEventAsync(ScheduleMovieEventRequest eventRequest);
    Task<MovieWithEvents> FindMovieByIdWithEventsAsync(string movieId);
    Task<IList<ExtendedMovieEvent>> FindMovieEventsForMonthAsync(int month, int year);
    Task<string> BookMovieEventAsync(string movieEventId, BookMovieEventRequest bookingRequest);
}
