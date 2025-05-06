using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.Services;
using Howestprime.Backoffice.ApiClient.Models.Requests;

namespace Howestprime.Backoffice.ViewModels;

public class PlanningViewModel
{
    private readonly IMovieEventService _movieEventService;
    private readonly IMovieService _movieService;

    public List<ExtendedMovieEvent> MovieEvents { get; private set; } = new();

    public PlanningViewModel(IMovieEventService movieEventService, IMovieService movieService)
    {
        _movieService = movieService;
        _movieEventService = movieEventService;
    }

    public async Task LoadMovieEventsAsync(int month, int year)
    {
        MovieEvents = (await _movieEventService.FindMovieEventsForMonthAsync(month, year)).ToList();
    }

    public async Task AddMovieEventAsync(MovieEvent newEvent)
    {
        // Maak een ScheduleMovieEventRequest aan
        var request = new ScheduleMovieEventRequest
        {
            MovieId = Guid.Parse(newEvent.MovieId ?? Guid.Empty.ToString()), // Converteer MovieId naar Guid
            RoomId = Guid.Parse(newEvent.Room?.Id ?? Guid.Empty.ToString()), // Converteer RoomId naar Guid
            StartDate = newEvent.Time // Gebruik de tijd van het evenement
        };

        // Roep de service aan om het evenement te plannen
        await _movieEventService.ScheduleMovieEventAsync(request);
    }

    public async Task<List<Movie>> GetMoviesAsync()
    {
        // Zorg ervoor dat je een service hebt die de films ophaalt
        return await _movieService.GetMoviesAsync();
    }
}