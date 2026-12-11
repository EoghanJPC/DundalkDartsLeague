using DundalkDartsLeague.Web.Services;
using DundalkDartsLeague.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
	.AddInteractiveServerComponents();

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
?? throw new InvalidOperationException(
"ApiBaseUrl is missing from appsettings.json");

builder.Services.AddHttpClient<LeagueApiClient>(client =>
client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddScoped<UserSession>();

builder.Services.AddHttpClient<LeagueApiClient>(client =>
client.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
	.AddInteractiveServerRenderMode();

app.Run();
