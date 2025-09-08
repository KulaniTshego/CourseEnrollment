using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace Client.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime? _js;

    public ApiService(HttpClient http, IJSRuntime? js = null)
    {
        _http = http;
        _js = js;
    }

    public void SetBearer(string token)
    {
        if (!string.IsNullOrEmpty(token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        else
            _http.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<HttpResponseMessage> RegisterAsync(object dto) => await _http.PostAsJsonAsync("api/auth/register", dto);
    public async Task<HttpResponseMessage> LoginAsync(object dto) => await _http.PostAsJsonAsync("api/auth/login", dto);
    public async Task<List<CourseDto>> GetCoursesAsync() => await _http.GetFromJsonAsync<List<CourseDto>>("api/courses") ?? new();
    public async Task<CourseDto?> GetCourseAsync(int id) => await _http.GetFromJsonAsync<CourseDto>($"api/courses/{id}");
    public async Task<HttpResponseMessage> EnrollAsync(object dto) => await _http.PostAsJsonAsync("api/enrollments", dto);
    public async Task<List<MyEnrollmentDto>> GetMyEnrollmentsAsync() => await _http.GetFromJsonAsync<List<MyEnrollmentDto>>("api/enrollments/my") ?? new();
    public async Task<HttpResponseMessage> UnenrollAsync(int courseId) => await _http.DeleteAsync($"api/enrollments/{courseId}");
}

public record CourseDto(int Id, string Title, string? Description);
public record MyEnrollmentDto(int Id, int CourseId, string CourseTitle);
