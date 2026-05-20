using Cenima_API_Later;
using Cenima_API_Later.Services;
using CenimaApiLayer.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace CenimaApiLayer
{


    public class UserDTO
    {
        public int userID { get; set; }
        public string userName { get; set; }
        public int roleID { get; set; }
        public string email { get; set; }
        public bool isActive { get; set; }
    }

    public class clsUser
    {

        static private string UserRoute = @"/User";

        static private string FullRoute { get; } = clsApiSettings.Route + UserRoute;
        static public async Task<bool> ValidateEmail(string email)
        {
            if (!EmailService.ValidateEmailRegex(email)) return false;

            using (HttpClient Client = new HttpClient())
            {

                try
                {
                    var Response = await Client.GetAsync($"{FullRoute}/ValidateEmail/{email}");
                    if (Response != null)
                    {
                        return Response.StatusCode == System.Net.HttpStatusCode.OK;
                    }
                }
                catch
                {
                    return false;
                }
            }
            return false;

        }


        static Utility.clsGeneralAPICalls GeneralAPICalls
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);

        static public async Task<HttpStatusCode> Login(string username, string password)
        {
            var ResponseTupel = await GeneralAPICalls.AddWithoutAuthentication($@"{FullRoute}/Login", new { userName = username, password = password });
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    Tokens.SaveTokens(await Response.Content.ReadAsStringAsync());
                    return HttpStatusCode.OK;

                }

                else return Response.StatusCode;

            }

            return HttpStatusCode.NotFound;

        }

        static public async Task<bool> ExchangeRefreshToken(string RefreshToken)
        {
            var ResponseTupel = await GeneralAPICalls.AddWithoutAuthentication(FullRoute + "/ExchangeRefreshToken", RefreshToken);
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    Tokens.SaveTokens(await Response.Content.ReadAsStringAsync());
                    return true;
                }
                else return false;
            }

            return false;

        }

        class InsertedDTO
        {
            public UserDTO dto { get; set; }
            public string Password { get; set; }
            public int Code { get; set; }
        }

        static public async Task<(HttpStatusCode ResponseCode, UserDTO DTO)> AddNewUser(UserDTO User, string Password, int Code)
        {
            var ResponseTupel = await GeneralAPICalls.AddWithAuthentication(FullRoute, new InsertedDTO { dto = User, Password = Password, Code = Code });
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.Created)
                {
                    UserDTO dto = JsonConvert.DeserializeObject<UserDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.Created, dto);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        public class ResponseUserDTO
        {
            public UserDTO DTO { get; set; }
            public string Role { get; set; }
        }

        static public async Task<(HttpStatusCode ResponseCode, ResponseUserDTO DTO)> GetCurrentUser()
        {

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetCurrentUser");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    ResponseUserDTO dto = JsonConvert.DeserializeObject<ResponseUserDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, dto);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode ResponseCode, ResponseUserDTO DTO)> GetUser(short UserID)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication($"{FullRoute}/GetUser/{UserID}");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    ResponseUserDTO dto = JsonConvert.DeserializeObject<ResponseUserDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, dto);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode response, List<ResponseUserDTO> DTO)> List()
        {
            var ResponseTupel = await GeneralAPICalls.ListWithAuthentication($"{FullRoute}/List");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<ResponseUserDTO> Users = JsonConvert.DeserializeObject<List<ResponseUserDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Users);

                }

                return (Response.StatusCode, null);
            }


            return (ResponseTupel.StatusCode, null);
        }


        static public async Task<HttpStatusCode> UpdateUserActivation(short UserID, bool IsActive)
        {
            string FullRoute = clsUser.FullRoute + "/" + ((IsActive) ? "ActiveateUser" : "DiactivateUser") + $"/{UserID}";
            var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication<object>(FullRoute, null);
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    return HttpStatusCode.OK;

                }

                return Response.StatusCode;
            }


            return ResponseTupel.StatusCode;
        }

        static public async Task<(HttpStatusCode Response, bool IsUserNameUsedBefore)> IsUserNameUsedBefore(string UserName)
        {
            var ResponseTuple = await GeneralAPICalls.GetWithAuthentication(FullRoute + $"/IsUserNameUsedBefore/{UserName}");
            var Response = ResponseTuple.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    bool IsActive = bool.Parse(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, IsActive);

                }

                return (Response.StatusCode, false);
            }


            return (ResponseTuple.StatusCode, false);
        }

        static public async Task<(HttpStatusCode Response, bool IsEmailUsedBefore)> IsEmailUsedBefore(string Email)
        {

            if (!EmailService.ValidateEmailRegex(Email)) return (HttpStatusCode.BadRequest, false);

            var ResponseTupel = await GeneralAPICalls.GetWithAuthentication(FullRoute + $"/IsEmailUsedBefore/{Email}");
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    bool IsActive = bool.Parse(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, IsActive);

                }

                return (Response.StatusCode, false);
            }


            return (ResponseTupel.StatusCode, false);

        }

        static public async Task<bool> ChangeUserPassword(string email, int Code, string NewPassword)
        {



            var ResponseTupel = await GeneralAPICalls.UpdateWithoutAuthentication(FullRoute + "/ChangePasswordByEmail",
               new { email = email, code = Code, newpassword = NewPassword });
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    return true;

                }

                return false;
            }


            return false;
        }

        static public async Task<bool> ChangeUserPassword(string OldPassword, string NewPassword)
        {

            var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication(FullRoute + "/ChangePassword"
                , new { oldPassword = OldPassword, newpassword = NewPassword });
            var Response = ResponseTupel.Response;

            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    return true;

                }

                return false;
            }


            return false;
        }

    }
}
