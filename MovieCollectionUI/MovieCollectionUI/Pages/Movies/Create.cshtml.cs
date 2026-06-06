using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCollectionUI.Models;
using MovieCollectionUI.Services;
using MovieCollectionApi.Dtos;

namespace MovieCollectionUI.Pages.Movies
{
    public class CreateModel : PageModel
    {
        private readonly ILogger<CreateModel> _logger;
        private readonly MovieApiService _api;

        public CreateModel(MovieApiService api, ILogger<CreateModel> logger)
        {
            _api = api;
            _logger = logger;
        }

        [BindProperty]
        public Movie Movie { get; set; }

        public void OnGet()
        {
            _logger.LogInformation("Loading Create page.");
            Movie = new Movie();
        }

        public async Task<IActionResult> OnPost() //Post new movie data to API to create new movie in database
        {
            if (!ModelState.IsValid) { 
                _logger.LogWarning("Create form submitted with invalid model state.");
                return Page();
            }

            var dto = new CreateMovieDto
            {
                Title = Movie.Title,
                ReleaseDate = Movie.ReleaseDate,
                Rating = (short)Movie.Rating,
                FanRating = (short)Movie.FanRating,
                Studio = Movie.Studio,
                FranchiseName = Movie.FranchiseName
            };

            _logger.LogInformation("Creating movie '{Title}'", Movie.Title);

            try
            {
                await _api.CreateMovieAsync(dto);
                _logger.LogInformation("Movie '{Title}' created successfully.", Movie.Title);
                TempData["Success"] = "Movie created successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create movie '{Title}'", Movie.Title);
                TempData["Error"] = "An error occurred while creating the movie.";
                return RedirectToPage("/Movies/Index");
            }

            return RedirectToPage("/Movies/Index");
        }
    }
}