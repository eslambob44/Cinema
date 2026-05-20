using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class MovieBooking
    {

        public long Id { get; set; }
        public int CustomerID { get; set; }
        public long ShowTimeID { get; set; }

        public enum enStatus { Pending , Completed , Canceled , Timeout , Moving,Stopped}
        public enStatus Status { get; set; } = enStatus.Pending;
        public DateTime BookingDate { get; set; } 
        public double? Cost { get; set; }
        public int? DiscountID { get; set; }
        public Customer Customer { get; set; }
        public ShowTime ShowTime { get; set; }
        public ICollection<Seat> Seats { get; set; }
    }
}
