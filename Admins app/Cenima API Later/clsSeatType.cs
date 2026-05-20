using Cenima_API_Later.Services;
using CenimaApiLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cenima_API_Later
{


    public class SeatTypeDTO
    {
        public int ID { get; set; }
        public string SeatType { get; set; }
        public int AdditionalCost { get; set; }
    }
    static public class clsSeatTypes
    {
        static private string SeatTypesRoute = @"/SeatType";

        static Utility.clsGeneralAPICalls GeneralAPICalls 
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);

        static private string FullRoute { get; } = clsApiSettings.Route + SeatTypesRoute;
        async static public Task<(HttpStatusCode StatusCode, List<SeatTypeDTO> SeatTypes)> ListSeatTypes( )
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication(FullRoute + "/ListSeatTypes");
            var Response = ResponseTupel.Response;
            if(Response != null )
            {
                if(Response .StatusCode == HttpStatusCode.OK)
                {
                    List<SeatTypeDTO> SeatTypes = JsonConvert.DeserializeObject
                        <List<SeatTypeDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, SeatTypes);
                }
                
            }
            return (ResponseTupel.StatusCode, null);    
        }

        async static public Task<(HttpStatusCode StatusCode , SeatTypeDTO SeatType)> GetSeatType(int ID)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication(FullRoute + $"/FindSeatTypeByID/{ID}");
            var Response = ResponseTupel.Response;
            if( Response != null )
            {
                if(Response .StatusCode == HttpStatusCode.OK )
                {
                    SeatTypeDTO SeatType = JsonConvert.DeserializeObject<SeatTypeDTO>(await Response.Content.ReadAsStringAsync()); 
                    return (HttpStatusCode.OK, SeatType);
                }
            }

            return (ResponseTupel.StatusCode, null);
        }

        async static public Task<(HttpStatusCode StatusCode, SeatTypeDTO SeatType)> GetSeatType(string SeatTypeName)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication(FullRoute + $"/FindSeatTypeByName/{SeatTypeName}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    SeatTypeDTO SeatType = JsonConvert.DeserializeObject<SeatTypeDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, SeatType);
                }
            }

            return (ResponseTupel.StatusCode, null);
        }

        async static public Task<HttpStatusCode> UpdateSeatType(SeatTypeDTO SeatType)
        {
            var ResponseTupel =await GeneralAPICalls.UpdateWithAuthentication(FullRoute + "/UpdateSeatType", SeatType);
            return ResponseTupel.StatusCode;
        }

        async static public Task<(HttpStatusCode StatusCode , SeatTypeDTO SeatType)> AddNewSeatType(SeatTypeDTO SeatType)
        {
            var ResponseTupel = await GeneralAPICalls.AddWithAuthentication(FullRoute + "/AddNewSeatType", SeatType);
            var Response = ResponseTupel.Response;
            if (Response!= null)
            {
                if(Response.StatusCode == HttpStatusCode.OK)
                {
                    SeatTypeDTO NewSeatType = JsonConvert.DeserializeObject
                        <SeatTypeDTO>(await Response.Content.ReadAsStringAsync());
                    return (Response.StatusCode, NewSeatType);
                }
            }
            return (ResponseTupel.StatusCode, null);
        }

        async static public Task<(HttpStatusCode StatusCode , bool IsUsedBefore)> IsSeatTypeUsedBefore(string SeatTypeName)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication(FullRoute + $"/IsSeatTypeUsed/{SeatTypeName}");
            var Response = ResponseTupel.Response;
            if (Response!= null)
            {
                if(Response.StatusCode == HttpStatusCode.OK)
                {
                    bool IsUsed = JsonConvert.DeserializeObject<bool>(await Response.Content.ReadAsStringAsync());
                    return (Response.StatusCode, IsUsed);
                }
            }
            return (ResponseTupel.StatusCode, false);
        }
    }
}
