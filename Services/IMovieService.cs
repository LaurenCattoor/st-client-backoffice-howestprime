using Howestprime.Backoffice.ApiClient.Models;
using Howestprime.Backoffice.ApiClient.Models.Requests;

namespace Howestprime.Backoffice.Services;

public interface IMovieService
{
    Task<List<Movie>> GetMoviesAsync(string? title = null, string? genre = null, string? userRole = null);
    Task<Movie> GetMovieByIdAsync(string id);
    Task<string> RegisterMovieAsync(RegisterMovieRequest movieRequest);
}
