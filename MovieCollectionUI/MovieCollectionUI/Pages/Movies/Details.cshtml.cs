using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCollectionUI.Models;
using MovieCollectionUI.Services;


namespace MovieCollectionUI.Pages.Movies
{
    public class DetailsModel : PageModel  //Displays details of a single movie
    {
      
        private readonly MovieApiService _api;
        public Movie Movie { get; set; }
        public DetailsModel(MovieApiService api)
            {
                _api = api;
            }
            
        public async Task<IActionResult> OnGet(int id)
        {
            Movie = await _api.GetMovieByIdAsync(id);
            if (Movie == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
