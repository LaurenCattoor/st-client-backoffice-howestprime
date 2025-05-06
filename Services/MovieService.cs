using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.ApiClient.Models.Requests;
using Howestprime.Backoffice.ApiClient;

namespace Howestprime.Backoffice.Services;

public class MovieService : IMovieService
{
    private readonly MoviesClientApi _moviesClientApi;

    public MovieService(MoviesClientApi moviesClientApi)
    {
        _moviesClientApi = moviesClientApi;
    }

    public async Task<List<Movie>> GetMoviesAsync(string? title = null, string? genre = null, string? userRole = null)
    {
        var result = await _moviesClientApi.GetMovies(title, genre, userRole);
        if (result.IsSuccess && result.Value?.Data != null)
        {
            return result.Value.Data.ToList();
        }

        Console.WriteLine($"Failed to load movies: {result.Error?.Title} - {result.Error?.Detail}");
        return new List<Movie>();
    }

    public async Task<Movie> GetMovieByIdAsync(string id)
    {
        var result = await _moviesClientApi.GetMovieById(id);
        if (result.IsSuccess && result.Value != null)
        {
            return result.Value;
        }

        Console.WriteLine($"Failed to load movie by ID: {result.Error?.Title} - {result.Error?.Detail}");
        throw new Exception("Failed to load movie by ID.");
    }

    public async Task<string> RegisterMovieAsync(RegisterMovieRequest movieRequest)
    {
        // Roep de RegisterMovieAsync-methode van MoviesClientApi aan
        var result = await _moviesClientApi.RegisterMovie(movieRequest);

        // Controleer of de API-aanroep succesvol was
        if (result.IsSuccess && result.Value != null)
        {
            return result.Value; // Retourneer het ID van de geregistreerde film
        }

        // Log een foutmelding als de API-aanroep mislukt
        Console.WriteLine($"Failed to register movie: {result.Error?.Title} - {result.Error?.Detail}");
        throw new Exception("Failed to register movie.");
    }
}