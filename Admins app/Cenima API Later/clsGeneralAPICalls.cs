//using Cenima_API_Later.Services;
//using CenimaApiLayer;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;
//using static CenimaApiLayer.clsUser;

//namespace Cenima_API_Later
//{
//    static internal class clsGeneralAPICalls
//    {

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> ListWithAuthentication(string FullRoute)
//        {
//            Tokens tokens = Tokens.GetTokens();
//            if (tokens == null) return (null, HttpStatusCode.Unauthorized);

//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.jwtToken);
//                    var Response = await Client.GetAsync($"{FullRoute}");
//                    if (Response != null)
//                    {
//                        if (Response.StatusCode == HttpStatusCode.Unauthorized)
//                        {
//                            if (await ExchangeRefreshToken(tokens.refreshToken))
//                            {
//                                return await ListWithAuthentication(FullRoute);
//                            }
//                            else return (null, HttpStatusCode.Unauthorized);
//                        }
//                        return (Response, Response.StatusCode);
//                    }


//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> ListWithoutAuthentication(string FullRoute)
//        {


//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    var Response = await Client.GetAsync($"{FullRoute}");
//                    if (Response != null)
//                        return (Response, Response.StatusCode);

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> GetWithAuthentication(string FullRoute)
//        {
//            Tokens tokens = Tokens.GetTokens();
//            if (tokens == null) return (null, HttpStatusCode.Unauthorized);

//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.jwtToken);
//                    var Response = await Client.GetAsync(FullRoute);
//                    if (Response != null)
//                    {
//                        if (Response.StatusCode == HttpStatusCode.Unauthorized)
//                        {
//                            if (await ExchangeRefreshToken(tokens.refreshToken))
//                            {
//                                return await GetWithAuthentication(FullRoute);
//                            }
//                            else return (null, HttpStatusCode.Unauthorized);
//                        }
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> GetWithoutAuthentication(string FullRoute)
//        {


//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    var Response = await Client.GetAsync(FullRoute);
//                    if (Response != null)
//                    {
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> AddWithAuthentication<TInput>(string FullRoute, TInput Object) where TInput : class
//        {
//            Tokens tokens = Tokens.GetTokens();
//            if (tokens == null) return (null, HttpStatusCode.Unauthorized);

//            using (HttpClient Client = new HttpClient())
//            {
//                Client.BaseAddress = new Uri(FullRoute);
//                string JsonBody = JsonConvert.SerializeObject(Object);

//                var Content = new StringContent(JsonBody, Encoding.UTF8, "application/json");
//                try
//                {
//                    Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.jwtToken);
//                    var Response = await Client.PostAsync("",Content);
//                    if (Response != null)
//                    {
//                        if (Response.StatusCode == HttpStatusCode.Unauthorized)
//                        {
//                            if (await ExchangeRefreshToken(tokens.refreshToken))
//                            {
//                                return await AddWithAuthentication(FullRoute, Object);
//                            }
//                        }
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> AddWithoutAuthentication<TInput>(string FullRoute, TInput Object) where TInput : class
//        {


//            using (HttpClient Client = new HttpClient())
//            {
//                Client.BaseAddress = new Uri(FullRoute);
//                string JsonBody = JsonConvert.SerializeObject(Object);

//                var Content = new StringContent(JsonBody, Encoding.UTF8, "application/json");
//                try
//                {
//                    var Response = await Client.PostAsync("",Content);
//                    if (Response != null)
//                    {
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> UpdateWithAuthentication<TInput>(string FullRoute, TInput Object) where TInput : class
//        {
//            Tokens tokens = Tokens.GetTokens();
//            if (tokens == null) return (null, HttpStatusCode.Unauthorized);



//            using (HttpClient Client = new HttpClient())
//            {
//                string JsonBody = JsonConvert.SerializeObject(Object);

//                var Content = new StringContent(JsonBody, Encoding.UTF8, "application/json");
//                try
//                {
//                    Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.jwtToken);
//                    var Response = await Client.PutAsync(FullRoute, Content);
//                    if (Response != null)
//                    {
//                        if (Response.StatusCode == HttpStatusCode.Unauthorized)
//                        {
//                            if (await ExchangeRefreshToken(tokens.refreshToken))
//                            {
//                                return await UpdateWithAuthentication(FullRoute, Object);
//                            }
//                        }
//                        return (Response, Response.StatusCode);

//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> UpdateWithoutAuthentication<TInput>(string FullRoute, TInput Object) where TInput : class
//        {


//            using (HttpClient Client = new HttpClient())
//            {
//                string JsonBody = JsonConvert.SerializeObject(Object);

//                var Content = new StringContent(JsonBody, Encoding.UTF8, "application/json");
//                try
//                {
//                    var Response = await Client.PutAsync(FullRoute, Content);
//                    if (Response != null)
//                    {
//                        return (Response, Response.StatusCode);

//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> DeleteWithAuthentication(string FullRoute)
//        {
//            Tokens tokens = Tokens.GetTokens();
//            if (tokens == null) return (null, HttpStatusCode.Unauthorized);

//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens.jwtToken);
//                    var Response = await Client.DeleteAsync(FullRoute);
//                    if (Response != null)
//                    {
//                        if (Response.StatusCode == HttpStatusCode.Unauthorized)
//                        {
//                            if (await ExchangeRefreshToken(tokens.refreshToken))
//                            {
//                                return await DeleteWithAuthentication(FullRoute);
//                            }
//                        }
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }

//        static public async Task<(HttpResponseMessage Response, HttpStatusCode StatusCode)> DeleteWithoutAuthentication(string FullRoute)
//        {

//            using (HttpClient Client = new HttpClient())
//            {

//                try
//                {
//                    var Response = await Client.DeleteAsync(FullRoute);
//                    if (Response != null)
//                    {
//                        return (Response, Response.StatusCode);
//                    }

//                }
//                catch
//                {

//                }
//            }
//            return (null, HttpStatusCode.BadRequest);
//        }


//    }
//}
