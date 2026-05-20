using API_Layer.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Utility;

namespace API_Layer.API_Calls
{

    public class CustomerDTO
    {
        public int customerID { get; set; }
        public string userName { get; set; }
        public string email { get; set; }

        [NonSerialized]
        public DateTime dateOfBirthField;

        public string dateOfBirth
        {
            get
            {
                return dateOfBirthField.ToString("yyyy-MM-dd");

            }

            set
            {
                dateOfBirthField = DateTime.Parse(value);
            }
        }
    }

    public class CustomerRegisterDTO : CustomerDTO
    {
        public string password { get; set; }
    }
    public class clsCustomer
    {


        static private readonly clsGeneralAPICalls GeneralAPICalls
           = new clsGeneralAPICalls(new JwtToken(), Refresh);

        static readonly private string BaseURL = APISettings.BaseURL + "Customer/";

        static async public Task<bool> Refresh(string RefreshToken)
        {
            var Result = await GeneralAPICalls.AddWithoutAuthentication<string>(BaseURL + "Refresh", RefreshToken);
            if (Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                JwtToken token = JsonConvert.DeserializeObject<JwtToken>
                    (await Result.Response.Content.ReadAsStringAsync());
                if (token != null)
                {
                    token.SaveTokens(token);
                    return true;
                }
            }
            return false;


        }

        static async public Task<APIResponse<CustomerDTO>> Register(CustomerRegisterDTO CustomerRequest)
        {
            var Result = await
                GeneralAPICalls.AddWithoutAuthentication<CustomerDTO>(BaseURL + "Register", CustomerRequest);
            APIResponse<CustomerDTO> Response = new APIResponse<CustomerDTO>();
            Response.StatusCode = Result.StatusCode;
            if (Result.StatusCode == System.Net.HttpStatusCode.Created)
            {
                CustomerDTO CustomerResponse =
                    JsonConvert.DeserializeObject<CustomerDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
                Response.Result = CustomerResponse;
            }
            else
            {
                Response.Messages = JsonConvert.DeserializeObject
                    <List<string>>(await Result.Response.Content.ReadAsStringAsync());
            }
            return Response;
        }

        static async public Task<APIResponse> ResendConfirmationEmail(string Email)
        {
            var Result = await GeneralAPICalls.GetWithoutAuthentication($"{BaseURL}ResendConfirmationEmail/{Email}");
            APIResponse Response = new APIResponse();
            try
            {
                Response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
            }
            catch { }
            Response.StatusCode = Result.StatusCode;

            return Response;
        }

        static async public Task<APIResponse<CustomerDTO>> GetCustomer()
        {
            var Result = await GeneralAPICalls.GetWithAuthentication($"{BaseURL}GetCustomer");
            APIResponse<CustomerDTO> Response = new APIResponse<CustomerDTO>();
            Response.StatusCode = Result.StatusCode;
            if (Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Response.Result =
                    JsonConvert.DeserializeObject<CustomerDTO>(await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    Response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return Response;
        }

        static async public Task<APIResponse> Login(string UserName, string Password)
        {
            var Result = await GeneralAPICalls.AddWithoutAuthentication($"{BaseURL}Login",
                new { userName = UserName, password = Password });
            APIResponse Response = new APIResponse();
            Response.StatusCode = Result.StatusCode;
            if (Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    Response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch { }
            }
            else
            {
                JwtToken token = JsonConvert.DeserializeObject<JwtToken>
                    (await Result.Response.Content.ReadAsStringAsync());
                token.SaveTokens(token);
            }

            return Response;
        }

        static async public Task<APIResponse> ChangePassword(string OldPassword, string NewPassword)
        {
            var Result = await GeneralAPICalls.UpdateWithAuthentication
                ($"{BaseURL}ChangePassword", new { oldPassword = OldPassword, newPassword = NewPassword });

            APIResponse Response = new APIResponse();
            Response.StatusCode = Result.StatusCode;
            if (Response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    Response.Messages.AddRange
                        (JsonConvert.DeserializeObject<List<string>>
                        (await Result.Response.Content.ReadAsStringAsync()));
                }
                catch (Exception ex) { }
            }

            return Response;
        }

        static async public Task<APIResponse> SendResetPasswordCode(string Email)
        {
            var Result = await GeneralAPICalls.GetWithoutAuthentication($"{BaseURL}SendResetPasswordCode/{Email}");
            APIResponse Response = new APIResponse();
            Response.StatusCode = Result.StatusCode;

            try
            {
                Response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
            }
            catch (Exception ex) { }
            return Response;
        }

        static async public Task<APIResponse> ResetPassword(string Email , string Code , string NewPassword)
        {
            var Result = 
                await GeneralAPICalls.UpdateWithoutAuthentication($"{BaseURL}ResetPassword",
                new { email = Email , code = Code , newPassword = NewPassword });
            APIResponse Response = new APIResponse ();
            Response.StatusCode = Result.StatusCode;

            try
            {
                Response.Messages .Add(await Result.Response.Content.ReadAsStringAsync());
            }catch (Exception ex) { }
            if (Response.Messages.Count > 0)
            {
                try
                {
                    Response.Messages.AddRange
                        (JsonConvert.DeserializeObject<List<string>>(await Result.Response.Content.ReadAsStringAsync()));
                }
                catch (Exception ex) { }
            }
            return Response;

        }

        static public APIResponse CheckPassword(string Password)
        {

            APIResponse response = new APIResponse ();
            bool IsValid = true;
            if (Password.Length < 8)
            {
                IsValid &= false;
                response.Messages.Add("Password must be 8 characters long");
            }

            if (!Password.Any(char.IsUpper))
            {
                IsValid &= false;
                response.Messages.Add("Password must contain capital letter");
            }

            // Check for at least one lowercase letter
            if (!Password.Any(char.IsLower))
            {
                IsValid &= false;
                response.Messages.Add("Password must contain small letter");
            }

            // Check for at least one digit
            if (!Password.Any(char.IsDigit))
            {
                IsValid &= false;
                response.Messages.Add("Password must contain number");
            }

            if (!IsValid)
                response.StatusCode = System.Net.HttpStatusCode.BadRequest;
            else response.StatusCode = System.Net.HttpStatusCode.OK;
            return response;


        }

        static public bool ValidateEmail(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
                return false;

            // Basic pattern: local-part@domain.tld
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(Email, pattern);
        }

        static public void Logout()
        {
            JwtToken token = new JwtToken();
            token.Clear();

        }

        static public async Task<APIResponse<ListContainer<MovieDTO>>>
            GetFavoriteMovies(int Page = 1)
        {
            var Result = await GeneralAPICalls.GetWithAuthentication
                ($"{BaseURL}GetFavoriteMovies?Page={Page}");
            APIResponse<ListContainer<MovieDTO>> Response 
                = new APIResponse<ListContainer<MovieDTO>>();
            Response.StatusCode = Result.StatusCode;
            if(Result.StatusCode==System.Net.HttpStatusCode.OK)
            {
                Response.Result = 
                    JsonConvert.DeserializeObject<ListContainer<MovieDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    Response.Messages .Add
                        (await Result.Response?.Content.ReadAsStringAsync ());
                }
                catch
                {

                }
            }
            return Response;
        }

        static public async Task<APIResponse> AddMovieToFavorite( long MovieID)
        {
            if ( MovieID < 1)
                return new APIResponse
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Messages = new List<string> { "Movie id can't be less than 0" }
                };

            var Result = await GeneralAPICalls.AddWithAuthentication<string>
                ($"{BaseURL}AddMovieToFavorite", MovieID.ToString());

            var Response = new APIResponse();
            Response.StatusCode = Result.StatusCode;
            if(Response.StatusCode!= System.Net.HttpStatusCode.OK)
            {
                try 
                {
                    Response.Messages.AddRange(JsonConvert.DeserializeObject<List<string>>
                        (await Result.Response.Content.ReadAsStringAsync()));

                }
                catch
                {

                }
            }

            return Response;
        }

        static public async Task<APIResponse<bool>> IsMovieInFavorite(long MovieID)
        {
            if (MovieID < 1)
                return new APIResponse<bool>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Messages = new List<string> { "Movie id can't be less than 0" }
                };

            var Result = await GeneralAPICalls.GetWithAuthentication
                ($"{BaseURL}IsMovieInFavorite/{MovieID}");
            var Response = new APIResponse<bool>();
            Response.StatusCode = Result.StatusCode;
            if(Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Response.Result = JsonConvert.DeserializeObject<bool>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    Response.Messages.Add(JsonConvert.DeserializeObject<string>
                        (await Result.Response.Content.ReadAsStringAsync()));
                }
                catch { }
                
            }
            return Response;
        }

        static public async Task<APIResponse> RemoveMovieFromFavorite(long MovieID)
        {
            if (MovieID < 1)
                return new APIResponse
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Messages = new List<string> { "Movie id can't be less than 0" }
                };

            var Result = await GeneralAPICalls.DeleteWithAuthentication
                ($"{BaseURL}RemoveMovieFromFavorite/{MovieID}");
            var Response = new APIResponse();
            Response.StatusCode = Result.StatusCode;
            if(Response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    Response.Messages.AddRange(JsonConvert.DeserializeObject<List<string>>
                        (await Result.Response.Content.ReadAsStringAsync()));
                }
                catch { }
            }
            return Response;
        }

    }
}
