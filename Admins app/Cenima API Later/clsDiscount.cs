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

    public enum enDiscountType
    {
        GlobalDiscounts = 1,
        MovieBasedDiscount = 2,
        GenraBasedDiscount = 3,
        ShowTimeBasedDiscount = 4
    }

    

    public class DiscountTypeDTO
    {
        public int ID { get; set; }
        public string Discount { get; set; }
    }
    public class DiscountDTO
    {
        public int DiscountID { get; set; }
        public int DiscountType { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public float DiscountPercentage { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class DiscountListDTO : DiscountDTO
    {
        public string DiscountTypeName { get; set; }
    }

    public class GenraBasedDiscountDTO : DiscountDTO
    {
        public int ID { get; set; }
        public short GenraID { get; set; }
    }

    public class GenraBasedDiscountFindResponse : GenraBasedDiscountDTO
    {
        public GenraDTO Genra { get; set; }
    }

    public class MovieBasedDiscountDTO : DiscountDTO
    {
        public int ID { set; get; }
        public long MovieID { get; set; }
    }
    public class MovieBasedDiscountFindResponse : MovieBasedDiscountDTO
    {
        public MovieDTO Movie { get; set; }
    }

    public class ShowTimeBasedDiscountDTO : DiscountDTO
    {
        public int ID { set; get; }
        public string TimeFrom
        {
            get
            {
                return ((TimeFromTime.Hour < 10) ? ("0" + TimeFromTime.Hour.ToString()) : TimeFromTime.Hour.ToString()) + ":" +
                    ((TimeFromTime.Minute < 10) ? ("0" + TimeFromTime.Minute.ToString()) : TimeFromTime.Minute.ToString())
                    + ":00";
            }
            set
            {
                TimeFromTime = TimeOnly.Parse(value);
            }

        }
        public string TimeTo
        {
            get
            {
                return $"{TimeToTime.Hour}:{TimeToTime.Minute}:00";
            }
            set
            {
                TimeToTime = TimeOnly.Parse(value);
            }
        }

        

        [NonSerialized]
        public TimeOnly TimeFromTime;

        [NonSerialized]
        public TimeOnly TimeToTime;
    }
    static public class clsDiscount
    {
        static Utility.clsGeneralAPICalls 
            GeneralAPICalls = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);
        static private string DiscountsRoute = @"/Discounts";

        static private string FullRoute { get; } = clsApiSettings.Route + DiscountsRoute;

        static private async Task<(HttpStatusCode ResponseCode, T DTO)> AddNewDiscount<T>
            (DiscountDTO Discount, string Route) where T : DiscountDTO
        {

            var ResponseTupel = await GeneralAPICalls.AddWithAuthentication((FullRoute + Route), Discount);
            var Response = ResponseTupel.Response;


            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    T dto = JsonConvert.DeserializeObject<T>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, dto);

                }

                return (Response.StatusCode, null);
            }



            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, DiscountDTO DTO)> AddNewGlobalDiscount
            (DiscountDTO Discount)
        {

            return await AddNewDiscount<DiscountDTO>(Discount, "/AddNewGlobalDiscount");
        }

        static public async Task<(HttpStatusCode ResponseCode, MovieBasedDiscountDTO DTO)> AddNewMovieBasedDiscount
            (MovieBasedDiscountDTO Discount)
        {

            return await AddNewDiscount<MovieBasedDiscountDTO>(Discount, "/AddNewMovieBasedDiscount");
        }

        static public async Task<(HttpStatusCode ResponseCode, GenraBasedDiscountDTO DTO)> AddNewGenraDiscount
            (GenraBasedDiscountDTO Discount)
        {
            return await AddNewDiscount<GenraBasedDiscountDTO>(Discount, "/AddNewGenraBasedDiscount");
        }

        static public async Task<(HttpStatusCode ResponseCode, ShowTimeBasedDiscountDTO DTO)> AddNewShowTimeDiscount
            (ShowTimeBasedDiscountDTO Discount)
        {
            return await AddNewDiscount<ShowTimeBasedDiscountDTO>(Discount, "/AddNewShowTimeBasedDiscount");
        }

        static private async Task<HttpStatusCode> UpdateDiscount(DiscountDTO Discount, string Route)
        {
            var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication(FullRoute + Route, Discount);
            var Response = ResponseTupel.Response;

            if (Response != null)
            {


                return Response.StatusCode;
            }


            return ResponseTupel.StatusCode;
        }

        static public async Task<HttpStatusCode> UpdateGlobalDiscount(DiscountDTO Discount)
        {
            return await UpdateDiscount(Discount, "/UpdateGlobalDiscount");
        }
        static public async Task<HttpStatusCode> UpdateMovieBasedDiscount(MovieBasedDiscountDTO Discount)
        {
            return await UpdateDiscount(Discount, "/UpdateMovieBasedDiscount");
        }
        static public async Task<HttpStatusCode> UpdateShowTimeBasedDiscount(ShowTimeBasedDiscountDTO Discount)
        {
            return await UpdateDiscount(Discount, "/UpdateShowTimeBasedDiscount");
        }
        static public async Task<HttpStatusCode> UpdateGenraBasedDiscount(GenraBasedDiscountDTO Discount)
        {
            return await UpdateDiscount(Discount, "/UpdateGenraBasedDiscount");
        }

        static private async Task<(HttpStatusCode ResponseCode, T DTO)> GetDiscount<T>
            (int DiscountID, string Route) where T : DiscountDTO
        {

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}{Route}/{DiscountID}");

            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    T dto = JsonConvert.DeserializeObject<T>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, dto);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, DiscountDTO DTO)> GetBasicDiscount(int DiscountID)
        {
            return await GetDiscount<DiscountDTO>(DiscountID, "/GetBasicDiscount");
        }

        static public async Task<(HttpStatusCode ResponseCode, DiscountDTO DTO)> GetGlobalDiscount(int DiscountID)
        {
            return await GetDiscount<DiscountDTO>(DiscountID, "/GetGlobalDiscount");
        }
        static public async Task<(HttpStatusCode ResponseCode, MovieBasedDiscountDTO DTO)> GetMovieBasedDiscount
        (int DiscountID)
        {
            return await GetDiscount<MovieBasedDiscountFindResponse>(DiscountID, "/GetMovieBasedDiscount");
        }
        static public async Task<(HttpStatusCode ResponseCode, GenraBasedDiscountFindResponse DTO)> GetGenraBasedDiscount
        (int DiscountID)
        {
            return await GetDiscount<GenraBasedDiscountFindResponse>(DiscountID, "/GetGenraBasedDiscount");
        }
        static public async Task<(HttpStatusCode ResponseCode, ShowTimeBasedDiscountDTO DTO)> GetShowTimeBasedDiscount
        (int DiscountID)
        {
            return await GetDiscount<ShowTimeBasedDiscountDTO>(DiscountID, "/GetShowTimeBasedDiscount");
        }

        static public async Task<(HttpStatusCode response, List<DiscountListDTO> Discounts)> ListActiveDiscounts()
        {

            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/ListActiveDiscounts");

            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<DiscountListDTO> Discounts = JsonConvert.DeserializeObject<List<DiscountListDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Discounts);

                }

                return (ResponseTupel.StatusCode, null);
            }


            return (HttpStatusCode.NotFound, null);
        }


        static public async Task<(HttpStatusCode response, List<DiscountTypeDTO> Discounts)> ListDiscountTypes()
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/ListDiscountTypes");
            var Response = ResponseTupel.Response;


            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<DiscountTypeDTO> DiscountTypes = JsonConvert.DeserializeObject<List<DiscountTypeDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, DiscountTypes);

                }

                return (Response.StatusCode, null);
            }



            return (ResponseTupel.StatusCode, null);
        }


        static public async Task<HttpStatusCode> DeleteDiscount(int DiscountID)
        {
            var Result = await GeneralAPICalls.
                DeleteWithAuthentication($"{FullRoute}/DeleteDiscount/{DiscountID}");
            return Result.StatusCode;
        }

    }
}
