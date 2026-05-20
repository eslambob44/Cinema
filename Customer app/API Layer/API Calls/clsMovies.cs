using API_Layer.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace API_Layer.API_Calls
{


    public class MovieWithShowTimesDTO
    {
        public MovieDTO Movie {  get; set; }
        public List<MovieShowTime> ShowTimes { get; set; }
    }

    public class MovieDTO
    {
        public int movieID { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public float rating { get; set; }
        public int? ageRating { get; set; }
        public string posterPath { get; set; }
        public int durationMinutes { get; set; }
        public DateTime releaseDate { get; set; }
        public string[] genras { get; set; }
    }


    public class MovieShowTime
    {
        public long id { get; set; }
        public int movieID { get; set; }
        public DateTime start { get; set; }
        public DateTime end { get; set; }
        public float ticketPrice { get; set; }
    }


    public class clsMovies
    {
        static private readonly clsGeneralAPICalls GeneralAPICalls
          = new clsGeneralAPICalls(new JwtToken(), clsCustomer.Refresh);

        static readonly private string BaseURL = APISettings.BaseURL + "Movies/";

        static public async Task<APIResponse<Utility.ListContainer<MovieDTO>>>
            GetNowPlayingMovie(int Page = 1, string MovieName = null, string Genra = null)
        {
            string Url = BaseURL + $"GetNowPlayingMovies?Page={Page}";
            if (!string.IsNullOrEmpty(MovieName))
                Url += $"&MovieName={MovieName}";
            if (!string.IsNullOrEmpty(Genra))
                Url += $"&Genra={Genra}";

            var Result = await GeneralAPICalls.GetWithoutAuthentication(Url);

            var Response = new APIResponse<ListContainer<MovieDTO>>();
            Response.StatusCode = Result.StatusCode;
            if (Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Response.Result =
                    JsonConvert.DeserializeObject<ListContainer<MovieDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());

            }
            else
            {
                try
                {
                    Response.Messages.Add(await Result.Response?.Content?.ReadAsStringAsync());
                }
                catch { }
            }

            return Response;


        }

        static public async Task<APIResponse<MovieWithShowTimesDTO>>
            GetMovie(int MovieID)
        {
            var Result = await GeneralAPICalls.GetWithoutAuthentication(
                $"{BaseURL}GetMovieWithItsShowTimesByID/{MovieID}");
            var Response = new APIResponse<MovieWithShowTimesDTO>();
            Response.StatusCode = Result.StatusCode;
            if(Response.StatusCode==System.Net.HttpStatusCode.OK)
            {
                Response.Result =
                    JsonConvert.DeserializeObject<MovieWithShowTimesDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try 
                {
                    Response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch { }
            }
            return Response;
        }
    }
}
