using System;
using Howestprime.Backoffice.ApiClient.Models;
using SharedRoom = Howestprime.Backoffice.Components.Shared.Room;
using Microsoft.AspNetCore.Components;

namespace Howestprime.Backoffice.Components.Pages
{
    public partial class Planning
    {
        private bool IsPopupVisible { get; set; } = false;
        private DateTime SelectedDay { get; set; }
        private List<Movie> Movies { get; set; } = new();
        private MovieEvent NewMovieEvent { get; set; } = new();
        private DateTime CurrentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        private List<string> DaysOfWeek = new() { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        private List<List<DateTime?>> Calendar = new();
        private string ErrorMessage { get; set; } = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            await LoadMovies();
            Console.WriteLine($"Movies loaded: {Movies.Count}");

            await LoadMovieEvents();
            Console.WriteLine($"Movie events loaded: {ViewModel.MovieEvents.Count()}");

            GenerateCalendar();
            Console.WriteLine($"Calendar generated with {Calendar.Count} weeks.");
        }

    
        private static readonly IList<SharedRoom> Rooms = new List<SharedRoom>
        {
            new SharedRoom("f38145ab-9f1e-4778-90f4-b911fb5e15a7", "Room 1", 100),
            new SharedRoom("45bfe58a-c9ba-44b6-911e-c1387f6e1ace", "Room 2", 200)
        };

        private async Task LoadMovies()
        {
            // Haal de lijst met films op via de API
            Movies = await ViewModel.GetMoviesAsync();
        }

        private async Task LoadMovieEvents()
        {
            // Haal de evenementen op via de ViewModel
            await ViewModel.LoadMovieEventsAsync(CurrentMonth.Month, CurrentMonth.Year);
        }

        private void GenerateCalendar()
        {
            Calendar.Clear();
            var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
            var daysInMonth = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);

            var currentDay = firstDayOfMonth;
            List<DateTime?> week = new List<DateTime?>();

            // Vul lege dagen aan het begin van de maand
            for (int i = 0; i < (int)firstDayOfMonth.DayOfWeek; i++)
            {
                week.Add(null);
            }

            // Vul de dagen van de maand
            for (int day = 1; day <= daysInMonth; day++)
            {
                if (week.Count == 7)
                {
                    Calendar.Add(week);
                    week = new List<DateTime?>();
                }

                week.Add(currentDay);
                currentDay = currentDay.AddDays(1);
            }

            // Vul lege dagen aan het einde van de maand
            while (week.Count < 7)
            {
                week.Add(null);
            }

            Calendar.Add(week);
        }

        private void OpenPopup(DateTime day)
        {
            Console.WriteLine($"OpenPopup called for day: {day}");
            SelectedDay = day;
            NewMovieEvent = new MovieEvent
            {
                Time = day,
                Room = new Room { Name = "Main Hall" },
                MovieId = Movies.FirstOrDefault()?.Id
            };
            IsPopupVisible = true;
        }

        private void ClosePopup()
        {
            IsPopupVisible = false;
        }

        private async Task SubmitMovieEvent()
        {
            try
            {
                // Verstuur het nieuwe evenement naar de API
                await ViewModel.AddMovieEventAsync(NewMovieEvent);
                IsPopupVisible = false;
                ErrorMessage = string.Empty; // Reset de foutmelding

                // Herlaad de evenementen
                await LoadMovieEvents();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error submitting movie event: {ex.Message}";
            }
        }

        private async Task PreviousMonth()
        {
            CurrentMonth = CurrentMonth.AddMonths(-1);
            await LoadMovieEvents();
            GenerateCalendar();
        }

        private async Task NextMonth()
        {
            CurrentMonth = CurrentMonth.AddMonths(1);
            await LoadMovieEvents();
            GenerateCalendar();
        }

        private string GetDayClass(DateTime? day)
        {
            if (!day.HasValue)
            {
                return "outside-month"; // Dagen die niet tot de maand behoren
            }

            if (day.Value.Month != CurrentMonth.Month)
            {
                return "outside-month"; // Dagen buiten de huidige maand
            }

            if (day.Value < DateTime.Today)
            {
                return "past-day"; // Dagen die al voorbij zijn
            }

            return "future-day"; // Dagen die nog niet voorbij zijn
        }

        private string GetRoomClass(string? roomName)
        {
            return roomName switch
            {
                "Room 1" => "room-1",
                "Room 2" => "room-2",
                _ => "room-default"
            };
        }
    }
}