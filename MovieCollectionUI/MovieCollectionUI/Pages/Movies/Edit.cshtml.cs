using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCollectionUI.Models;
using MovieCollectionUI.Services;
using MovieCollectionApi.Dtos;

namespace MovieCollectionUI.Pages.Movies
{
    public class EditModel : PageModel
    {
        private readonly ILogger<EditModel> _logger;
        private readonly MovieApiService _api;

        public EditModel(MovieApiService api, ILogger<EditModel> logger)
        {
            _api = api;
            _logger = logger;
        }

        [BindProperty]
        public Movie Movie { get; set; }

        public async Task<IActionResult> OnGet(int id) //Get movie details to populate form
        {
            _logger.LogInformation("Loading Edit page for movie {Id}", id);
            try
            {
                Movie = await _api.GetMovieByIdAsync(id);
                if (Movie == null)
                {
                    _logger.LogWarning("Movie {Id} not found for editing.", id);
                    return NotFound();
                }
            }
            catch (Exception ex) {
                _logger.LogError(ex, "An error occurred while loading the Edit page for movie {Id}", id);
                TempData["Error"] = "An error occurred while loading the movie details.";
                return RedirectToPage("/Movies/Index");
            }

                return Page();
        }

        public async Task<IActionResult> OnPost() //Post edit changes to API
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Edit form submitted with invalid model state.");
                return Page();
            }

            _logger.LogInformation("Updating Movie {Id}", Movie.MovieId);
           // Console.WriteLine("ONPOST FIRED");
            var dto = new UpdateMovieDto
            {
                Title = Movie.Title,
                ReleaseDate = Movie.ReleaseDate,
                Rating = (short)Movie.Rating,
                FanRating = (short)Movie.FanRating,
                Studio = Movie.Studio,
                FranchiseName = Movie.FranchiseName
            };

            try
            {
                await _api.UpdateMovieAsync(Movie.MovieId, dto);
                _logger.LogInformation("Movie {Id} updated successfully.", Movie.MovieId);
                TempData["Success"] = "Movie updated successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update movie {Id}", Movie.MovieId);
                TempData["Error"] = "Failed to update movie.";
            }

            

            return RedirectToPage("/Movies/Index");
        }
    }
}
