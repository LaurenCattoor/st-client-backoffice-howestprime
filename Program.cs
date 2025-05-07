using Howestprime.Backoffice.ApiClient;
using Howestprime.Backoffice.Components;
using Howestprime.Backoffice.Services;
using Howestprime.Backoffice.ViewModels;
using Howestprime.Backoffice.ViewModels.Register;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IMovieEventService, MovieEventService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<PlanningViewModel>();
builder.Services.AddScoped<RegisterViewModel>();


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 

builder.Services.AddHttpClient<MoviesClientApi>(client =>
{
    var apiSettings = builder.Configuration.GetSection("Api");
    client.BaseAddress = new Uri(apiSettings["BaseUrl"] ?? "");
    Console.WriteLine($"BaseUrl: {client.BaseAddress}");
    client.Timeout = TimeSpan.FromSeconds(int.Parse(apiSettings["Timeout"] ?? "30"));
});


var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
