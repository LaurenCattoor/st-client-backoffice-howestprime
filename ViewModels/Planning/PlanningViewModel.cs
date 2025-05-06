using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.Services;

namespace Howestprime.Backoffice.ViewModels;

public class PlanningViewModel
{
    private readonly IMovieEventService _movieEventService;

    public List<ExtendedMovieEvent> MovieEvents { get; private set; } = new();

    public PlanningViewModel(IMovieEventService movieEventService)
    {
        _movieEventService = movieEventService;
    }

    public async Task LoadMovieEventsAsync(int month, int year)
    {
        MovieEvents = (await _movieEventService.FindMovieEventsForMonthAsync(month, year)).ToList();
    }
}