using Cenima_API_Later.Services;
using CenimaApiLayer;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMDbLib.Objects.General;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.Search;
using static CenimaApiLayer.clsUser;

namespace Cenima_API_Later
{

    static public class clsTMDBMovie
    {

        static private string MovieRoute = @"/Movies/TMDB";
        static JsonSerializerSettings _Options = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver()

        };

        static private string FullRoute { get; } = clsApiSettings.Route + MovieRoute;


        static Utility.clsGeneralAPICalls GeneralAPICalls
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);


        static public async Task<(HttpStatusCode ResponseCode, Movie movie)> GetMovieByID(long TMDBMovieID)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetMovieByID/{TMDBMovieID}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    string Json = await Response.Content.ReadAsStringAsync();
                    Movie movie = JsonConvert.DeserializeObject<Movie>(Json, _Options);
                    return (HttpStatusCode.OK, movie);

                }

                return (Response.StatusCode, null);
            }



            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, SearchContainer<SearchMovie> movies)>
            ListMoviesByName(string MovieName, int Page = 0)
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/SearchMovie/{MovieName}?page={Page}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    string Json = await Response.Content.ReadAsStringAsync();
                    SearchContainer<SearchMovie> movies = JsonConvert.DeserializeObject<SearchContainer<SearchMovie>>(Json, _Options);
                    return (HttpStatusCode.OK, movies);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, string URL)> GetImageUrl(string ImagePath)
        {





            if (ImagePath == null) return (HttpStatusCode.BadRequest, null);

            if (ImagePath[0] == '/') ImagePath = ImagePath.Remove(0, 1);

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetImageUrl/%2F{ImagePath}");
            var Response = ResponseTupel.Response;


            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    string Json = await Response.Content.ReadAsStringAsync();
                    string ImageURL = JsonConvert.DeserializeObject<string>(Json, _Options);
                    return (HttpStatusCode.OK, ImageURL);

                }

                return (Response.StatusCode, null);



            }
            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, SearchContainer<SearchMovie> Movies)> GetNowPlayingMovies(int Page = 0)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetNowPlayingMovies?page={Page}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    string Json = await Response.Content.ReadAsStringAsync();
                    SearchContainer<SearchMovie> Movies = JsonConvert.DeserializeObject<SearchContainer<SearchMovie>>(Json, _Options);
                    return (HttpStatusCode.OK, Movies);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }
    }
}
