using CinemaApi.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using TMDbLib;
using TMDbLib.Client;
using TMDbLib.Objects.General;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.Search;
namespace CinemaApi.Controllers
{
    [Route("api/Movies/TMDB")]
    [ApiController]
    public class TMDBMovies : ControllerBase
    {
        private TMDbClient Client;
        public TMDBMovies(IOptions<TMBDOptions> TMBDOption)
        {
            this.TMBDOption = TMBDOption;
            Client = new TMDbClient(TMBDOption.Value.TmdbApiKey);


        }

        public IOptions<TMBDOptions> TMBDOption { get; }


        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("GetMovieByID/{MovieID}")]

        public async Task<ActionResult<Movie>> GetMovieByID(int MovieID)
        {
            Movie movie = await Client.GetMovieAsync(MovieID);
            return Ok(movie);
        }


        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("SearchMovie/{MovieName}")]

        public async Task<ActionResult<SearchContainer<SearchMovie>>> SearchMovie(string MovieName, int Page = 0)
        {
            return Ok(await Client.SearchMovieAsync(MovieName, page: Page));
        }

        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("GetNowPlayingMovies")]

        public async Task<ActionResult<SearchContainer<SearchMovie>>> GetNowPlayingMovies(int Page = 0)
        {
            return Ok(await Client.GetMovieNowPlayingListAsync(page: Page));
        }


        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet("GetImageUrl/{ImagePath}")]

        public async Task<ActionResult<string>> GetImageUrl(string ImagePath)
        {
            await Client.GetConfigAsync();
            return Ok(Client.GetImageUrl("w500", ImagePath));
        }

        class MovieImagesResponse
        {
            public string PosterUrl { get; set; }
            public string BackdropUrl { get; set; }
            public string[] Images { get; set; }
        }





    }
}
