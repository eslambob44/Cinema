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

namespace Cenima_API_Later
{
    static public class clsGenra
    {
        static private string MoviesRoute = @"/Genras";
        static Utility.clsGeneralAPICalls GeneralAPICalls 
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);

        static private string FullRoute { get; } = clsApiSettings.Route + MoviesRoute;

        static public async Task<(HttpStatusCode response, List<GenraDTO> Genras)> ListGenras()
        {

            var ResponseTupel = await GeneralAPICalls.ListWithoutAuthentication($"{FullRoute}/List");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<GenraDTO> ShowTimes
                        = JsonConvert.DeserializeObject<List<GenraDTO>>
                        (await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, ShowTimes);

                }

                return (Response.StatusCode, null);
            }



            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, GenraDTO Genra)> GetGenra(string GenraName)
        {

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetGenraByName/{GenraName}");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    GenraDTO Genra = JsonConvert.DeserializeObject<GenraDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Genra);

                }


                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }
    }
}
