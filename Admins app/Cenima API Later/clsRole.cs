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

    public class RoleDTO
    {
        public int RoleID { get; set; }
        public string Role { get; set; }
    }
    public class clsRole

    {

        static Utility.clsGeneralAPICalls GeneralAPICalls 
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);

        static private string FullRoute { get; } = clsApiSettings.Route + @"/Role";
        static public async Task<(HttpStatusCode response, List<RoleDTO> DTO)> List()
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/List");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<RoleDTO> Roles = JsonConvert.DeserializeObject<List<RoleDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Roles);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, RoleDTO DTO)> GetRole(int RoleID)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetRoleByID/" + RoleID);
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    RoleDTO Role = JsonConvert.DeserializeObject<RoleDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Role);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, RoleDTO DTO)> GetRole(string RoleName)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetRoleByName/" + RoleName);
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    RoleDTO Role = JsonConvert.DeserializeObject<RoleDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Role);

                }

                return (Response.StatusCode, null);
            }

            return (ResponseTupel.StatusCode, null);
        }



    }
}
