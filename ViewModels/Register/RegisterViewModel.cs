using Howestprime.Backoffice.ApiClient.Models.Requests;
using Howestprime.Backoffice.Services;
using System.Threading.Tasks;

namespace Howestprime.Backoffice.ViewModels.Register
{
    public class RegisterViewModel
    {
        private readonly IMovieService _movieService;

        public RegisterViewModel(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public RegisterMovieRequest Movie { get; set; } = new RegisterMovieRequest();
        public string SuccessMessage { get; private set; } = string.Empty;
        public string ErrorMessage { get; private set; } = string.Empty;

        public async Task AddMovieAsync()
        {
            try
            {
                await _movieService.RegisterMovieAsync(Movie);
                SuccessMessage = $"Movie '{Movie.Title}' registered successfully!";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
            }
        }
    }
}