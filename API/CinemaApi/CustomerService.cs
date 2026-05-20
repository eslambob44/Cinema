using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CinemaApi
{
    
    public class CustomerService 
    {

        static public int? GetCustomerID(ClaimsPrincipal User)
        {
            int? CustomerID = null;
            if (int.TryParse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value.ToString(),
                out int Temp))

            {
                CustomerID = Temp;
            }
            return CustomerID;
        }
    }
}
