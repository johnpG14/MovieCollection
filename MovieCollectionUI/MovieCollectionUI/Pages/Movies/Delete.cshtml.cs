using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using MovieCollectionUI.Models;
using MovieCollectionUI.Services;

namespace MovieCollectionUI.Pages.Movies
{
    public class DeleteModel : PageModel
    {
        private readonly MovieApiService _api;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(MovieApiService api, ILogger<DeleteModel> logger)
        {
            _api = api;
            _logger = logger;
        }

        [BindProperty]
        public Movie Movie { get; set; }

        public async Task<IActionResult> OnGet(int id)  //Get movie details to confirm deletion
        {
            _logger.LogInformation("Loading Delete confirmation page for movie {Id}", id);
            try
            {
                Movie = await _api.GetMovieByIdAsync(id);
                if (Movie == null)
                {
                    _logger.LogWarning("Movie {Id} not found for deletion.", id);
                    return NotFound();
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load movie {Id} for deletion.", id);
                TempData["Error"] = "An error occurred while loading the movie details.";
                return RedirectToPage("/Movies/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPost(int id) //Post delete request to API to remove movie from database
        {
            _logger.LogInformation("Deleting movie {Id}", id);

            try
            {
                await _api.DeleteMovieAsync(id);
                _logger.LogInformation("Movie {Id} deleted successfully.", id);
                TempData["Success"] = "Movie deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete movie {Id}", id);
                TempData["Error"] = "An error occurred while deleting the movie.";
            }

            return RedirectToPage("/Movies/Index");
        }
    }
}