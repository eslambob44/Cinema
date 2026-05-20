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


    public class GenraDTO
    {
        public int GenraID { get; set; }
        public string GenraName
        {
            get; set;
        }
    }
    public class clsGenra
    {
        static private clsGeneralAPICalls GeneralAPICalls
            = new clsGeneralAPICalls(new JwtToken(), clsCustomer.Refresh);
        static private string BaseURL = APISettings.BaseURL + "Genras/";


        static public async Task<APIResponse<List<GenraDTO>>> ListGenras()
        {
            var Result = await GeneralAPICalls.ListWithoutAuthentication(BaseURL + "List");
            APIResponse<List<GenraDTO>> Response = new APIResponse<List<GenraDTO>>();
            Response.StatusCode = Result.StatusCode;
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Response.Result = 
                    JsonConvert.DeserializeObject<List<GenraDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            return Response;
        }




    }

}
