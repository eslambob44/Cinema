using Cenima_API_Later.Services;
using CenimaApiLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static CenimaApiLayer.clsUser;

namespace Cenima_API_Later
{

    public class MovieDTO
    {
        public long MovieID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public int? AgeRating { get; set; }
        public string PosterPath { get; set; }
        public short DurationMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string[] Genras { get; set; }
    }

    public class ShowTime
    {
        public int ID { get; set; }
        public long MovieID { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public double TicketPrice { get; set; }
    }

    public class GenraDTO
    {
        public int GenraID { get; set; }
        public string GenraName { get; set; }
    }

    public class MovieWithShowTimes
    {
        public MovieDTO Movie { get; set; }
        public List<ShowTime> ShowTimes { get; set; }
    }
    static public class clsMovie
    {

        static Utility.clsGeneralAPICalls GeneralAPICalls
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);
        static private string MoviesRoute = @"/Movies";

        static private string FullRoute { get; } = clsApiSettings.Route + MoviesRoute;


        static public async Task<(HttpStatusCode response, ListContainer<MovieDTO> Movies)> ListNowPlayingMovies(int Page = 1, string MovieName = null)
        {

            string URL = $"{FullRoute}/GetNowPlayingMovies?Page={Page}";
            if (!string.IsNullOrEmpty(MovieName))
                URL += $"&MovieName={MovieName}";
            var ResponseTupel = await GeneralAPICalls.GetWithoutAuthentication(URL);


            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    ListContainer<MovieDTO> Movies = JsonConvert.DeserializeObject<ListContainer<MovieDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Movies);

                }
                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, ListContainer<MovieDTO> Movies)> SearchMovies(string MovieName)
        {


            var ResponseTupel = await GeneralAPICalls.GetWithoutAuthentication($"{FullRoute}/SearchMovie/{MovieName}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    ListContainer<MovieDTO> Movies = JsonConvert.DeserializeObject<ListContainer<MovieDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Movies);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }


        static public async Task<(HttpStatusCode response, MovieWithShowTimes Movie)> GetMovieByID(long MovieID)
        {



            var ResponseTupel = await GeneralAPICalls.GetWithoutAuthentication($"{FullRoute}/GetMovieByID/{MovieID}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    MovieWithShowTimes Movie = JsonConvert.DeserializeObject<MovieWithShowTimes>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Movie);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);

        }

        static public async Task<(HttpStatusCode response, ShowTime showTime)> ScheduleMovieTime(ShowTime showTime)
        {

            var ResponseTupel = await GeneralAPICalls.AddWithAuthentication($"{FullRoute}/ScheduleMovie", showTime);
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    ShowTime ShowTimeResponse = JsonConvert.DeserializeObject<ShowTime>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, ShowTimeResponse);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, List<(ShowTime ShowTime, string MovieName)> ShowTimes)> ListShowTimes()
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/ListShowTimes");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<(ShowTime ShowTime, string MovieName)> ShowTimes
                        = JsonConvert.DeserializeObject<List<(ShowTime ShowTime, string MovieName)>>
                        (await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, ShowTimes);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, List<ShowTime> ShowTimes)> GetShowTimesInDay(DateTime Day)
        {

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetShowTimesInDay/{Day.ToString("yyyy-MM-dd")}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<ShowTime> ShowTimes = JsonConvert.DeserializeObject<List<ShowTime>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, ShowTimes);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, List<ShowTime> ShowTimes)> GetTimesOverlappingWithStartAndEndTimes
            (DateTime Start, DateTime End)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetTimesOverlappingWithStartAndEndTimes/{Start.ToString("yyyy-MM-ddTHH:mm")}/{End.ToString("yyyy-MM-ddTHH:mm")}");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<ShowTime> ShowTimes = JsonConvert.DeserializeObject<List<ShowTime>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, ShowTimes);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }




    }
}
