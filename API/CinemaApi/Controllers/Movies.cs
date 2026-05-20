using CinamaDataAccessLayer.Data;
using CinemaApi.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Utility;
using static clsMovieData;
using static clsMovieShowTimeData;

namespace CinemaApi.Controllers
{
    [Route("api/Movies")]
    [ApiController]
    public class Movies : ControllerBase
    {
        private readonly clsMovieWithContextData _movieBusiness;

        public IOptions<TMBDOptions> TMDBOptions { get; }

        public Movies(IOptions<TMBDOptions> TMDBOptions , clsMovieWithContextData movieBusiness)
        {
            this.TMDBOptions = TMDBOptions;
            this._movieBusiness = movieBusiness;
        }


        public class MovieWithItsActiveShowTimesResponse
        {
            public MovieDTO Movie { get; set; }
            public List<MovieShowTimeDTO> ShowTimes { get; set; }
        }

        [HttpGet("GetMovieByID/{MovieID}" ,Name ="GetMovieByID")]
        public ActionResult<MovieDTO> GetMovieByID(int MovieID)
        {

            clsMovie Movie = clsMovie.Find(MovieID);
            if (Movie == null) return NotFound("Movie not found!");

            var ShowTimes = Movie.GetActiveMovieShowTimes();
            return Ok(new MovieWithItsActiveShowTimesResponse() { Movie = Movie.DTO, ShowTimes = ShowTimes });
            

        }

        [HttpGet ("GetMovieWithItsShowTimesByID/{MovieID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<MovieWithItsShowTimesDTO>> GetMovieWithItsShowTimesByID(int MovieID)
        {
            var Result = await _movieBusiness.GetMovie(MovieID);
            if (Result != null)
                return Ok(Result);
            else return NotFound("Can't find movie");
        }


        [HttpGet("SearchMovie/{MovieName}")]
        async public Task<ActionResult<ListContainer<MovieDTO>>> SearchMovies(string MovieName , int Page = 1)
        {
            return Ok(await clsMovie.ListAsync(MovieName, Page));
        }

        [HttpGet("GetNowPlayingMovies")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        async public Task<ActionResult<ListContainer<MovieDTO>>> SearchMovies( int Page = 1 
             , string MovieName = null , string Genra = null)
        {
            var Movies = await clsMovie.ListCurrentPlayedMoviesAsync(Page, MovieName, Genra);
            if (Movies != null)
                return Ok(Movies);
            else return BadRequest("Can't find movies");
        }



        [HttpPost("ScheduleMovie")]
        [Authorize(Roles ="Admin,Staff")]
        [Authorize(Policy ="IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<MovieShowTimeDTO>> ScheduleMovie(MovieShowTimeDTO DTO)
        {
            clsMovieShowTime MovieShowTime = new clsMovieShowTime(TMDBOptions.Value.TmdbApiKey);
            MovieShowTime.CopyFromDTO(DTO);
            if (await MovieShowTime.SaveAsync()) return Ok(MovieShowTime.DTO);
            else return BadRequest();
        }


        [HttpGet("ListShowTimes")]

        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult <List<(MovieShowTimeDTO ShowTime, string MovieName)>> ListAllShowTimes()
        {
            return clsMovieShowTime.List();
        }

        [HttpGet("GetTimesOverlappingWithStartAndEndTimes/{Start}/{End}")]

        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<MovieShowTimeDTO>> GetTimesOverlappingWithStartAndEndTimes(DateTime Start , DateTime End)
        {
            return Ok(clsMovieShowTime.GetTimesOverlappingWithStartAndEndTimes(Start,End));
        }

        [HttpGet("GetShowTimesInDay/{Day}")]

        [Authorize(Roles = "Admin,Staff")]
        [Authorize(Policy = "IsActive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<MovieShowTimeDTO>> GetShowTimesInDay(DateTime Day)
        {
            return Ok(clsMovieShowTime.GetShowTimesInDay(Day));
        }

    }
}
