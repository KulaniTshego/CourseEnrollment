using Client;
using Client.Services;
using Client.Shared;
using CourseEnrollment.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http.Headers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// point to server API base (adjust port if needed)
builder.Services.AddScoped<ApiService>(sp =>
{
    var http = new HttpClient { BaseAddress = new Uri("https://localhost:5001/") };
    return new ApiService(http);
});

builder.Services.AddScoped<JwtAuthStateProvider>();
builder.Services.AddScoped<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthStateProvider>());
builder.Services.AddAuthorizationCore();
builder.Services.AddSingleton<InMemoryUserAuth>();
builder.Services.AddSingleton<InMemoryCourseService>();


await builder.Build().RunAsync();
