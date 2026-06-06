using Microsoft.EntityFrameworkCore;
using MovieCollectionApi.Data;
using MovieCollectionApi.Dtos;
using MovieCollectionUI.Models;
using System.Net.Http;
using System.Net.Http.Json;


namespace MovieCollectionUI.Services
{
    public class MovieApiService
    {
        private readonly HttpClient _http;
        private readonly ILogger<MoviesController> _logger;

        public MovieApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Movie>> GetMoviesAsync() // Get all movies from the API
        {
            return await _http.GetFromJsonAsync<List<Movie>>("api/movies");
        }


        public async Task<Movie> GetMovieByIdAsync(int id) // Get a single movie by its ID from the API
        {
            return await _http.GetFromJsonAsync<Movie>($"api/movies/{id}");
        }
        public async Task UpdateMovieAsync(int id, UpdateMovieDto dto) // Update a movie by sending a PUT request to the API
        {
            var json = System.Text.Json.JsonSerializer.Serialize(dto);// Log the JSON representation of the incoming DTO
            Console.WriteLine("JSON SENT TO API:");
            Console.WriteLine(json);
            await _http.PutAsJsonAsync($"api/movies/{id}", dto);
        }
        public async Task CreateMovieAsync(CreateMovieDto dto) // Create a new movie by sending a POST request to the API
        {
            var json = System.Text.Json.JsonSerializer.Serialize(dto);
            Console.WriteLine("JSON SENT TO API (CREATE):");
            Console.WriteLine(json);

            await _http.PostAsJsonAsync("api/movies", dto);
        }
        public async Task DeleteMovieAsync(int id) // Delete a movie by sending a DELETE request to the API
        {
            Console.WriteLine($"DELETE SENT TO API: {id}");
            await _http.DeleteAsync($"api/movies/{id}");
        }
        public async Task<List<Movie>> GetMoviesAsync(string? search = null, string? sort = null, string? direction = null) // Get movies with optional search, sort, and direction parameters
        {
            var url = "api/movies";

            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(search))
                queryParams.Add($"search={search}");

            if (!string.IsNullOrWhiteSpace(sort))
                queryParams.Add($"sort={sort}");

            if (!string.IsNullOrWhiteSpace(direction))
                queryParams.Add($"direction={direction}");

            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            return await _http.GetFromJsonAsync<List<Movie>>(url);
        }
    }
}
