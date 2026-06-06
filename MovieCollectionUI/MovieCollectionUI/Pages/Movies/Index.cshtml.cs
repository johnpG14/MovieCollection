using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCollectionUI.Models;
using MovieCollectionUI.Services;

namespace MovieCollectionUI.Pages.Movies
{

    public class MoviesModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly MovieApiService _api;

        [BindProperty(SupportsGet = true)]
        public string? Sort { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Direction { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        public List<Movie> Movies { get; set; }

        
        public async Task OnGet()  //Get all movies from API to display on page, with optional sorting and searching parameters
        {
            Movies = await _api.GetMoviesAsync(Search , Sort, Direction);
        }

        public async Task OnGetAsync(string? search, string? sort, string? direction)
        {
            _logger.LogInformation("Loading Index page. Search='{Search}', Sort='{Sort}', Direction='{Direction}'",
                search, sort, direction);

            try
            {
                Movies = await _api.GetMoviesAsync(search, sort, direction);
                _logger.LogInformation("Loaded {Count} movies.", Movies.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load movies on Index page.");
                TempData["Error"] = "Failed to load movies.";
            }
        }
    }
}
