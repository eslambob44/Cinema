using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class MovieBookingRefund
    {
        public long Id { get; set; }
        public long BookingId { get; set; }
        public double Refund {  get; set; }

        public MovieBooking Booking { get; set; }
    }
}
