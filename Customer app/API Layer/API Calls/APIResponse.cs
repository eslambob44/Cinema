using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace API_Layer.API_Calls
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode;

        public List<string> Messages = new List<string>();
    }

    public class APIResponse<TResult> : APIResponse
    {
        public TResult Result;
    }
}
