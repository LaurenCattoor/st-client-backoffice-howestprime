namespace Howestprime.Backoffice.Components.Pages;

public partial class RegisterMovie
{
    private async Task RegisterMovieAsync()
    {
        await ViewModel.AddMovieAsync();
    }
}
