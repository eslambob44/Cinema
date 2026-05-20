using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class MovieBookingSeats
    {

        public int Id { get; set; }
        public long MovieBookingID { get; set; }
        public short SeatID { get; set; }

        public MovieBooking MovieBooking { get; set; }
        public Seat Seat { get; set; }
    }
}
