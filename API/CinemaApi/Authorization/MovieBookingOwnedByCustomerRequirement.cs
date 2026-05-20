using Microsoft.AspNetCore.Authorization;

namespace CinemaApi.Authorization
{
    public class MovieBookingOwnedByCustomerRequirement: IAuthorizationRequirement
    {
    }
}
