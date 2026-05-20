using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public  class MovedMovieBooking
    {
        public int ID { get; set; }
        public long PrevBookingID { get; set; }
        public long NewBookingID { get; set; }

        public MovieBooking PrevBooking {  get; set; }
        public MovieBooking NewBooking { get; set; }
        
    }
}
