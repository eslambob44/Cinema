using CinemaBusinessLayer;
using Microsoft.AspNetCore.Authorization;

namespace CinemaApi.Authorization
{
    public class MovieBookingOwnedByCustomerHandler : AuthorizationHandler<MovieBookingOwnedByCustomerRequirement, long>
    {
        private readonly clsMovieBooking _movieBooking;

        public MovieBookingOwnedByCustomerHandler(clsMovieBooking movieBooking)
        {
            this._movieBooking = movieBooking;
        }
        async protected override Task HandleRequirementAsync
            (AuthorizationHandlerContext context, MovieBookingOwnedByCustomerRequirement requirement
            , long resource)
        {
            int? CustomerID = CustomerService.GetCustomerID(context.User);
            if (CustomerID == null)
                return;

            var BookingCustomerID = await _movieBooking.GetCustomerID(resource);
            if (BookingCustomerID == null) return;

            if (BookingCustomerID.Value == CustomerID.Value)
                context.Succeed(requirement);
            return;

        }
    }
}
