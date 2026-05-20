using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class Payment
    {
        public string OrderID { get; set; }
        public long BookingID { get; set; }
        public string CheckoutID { get; set; }
        public double? Amount { get; set; }
        public string PaymentGateway {  get; set; }
        public double? RefundAmount { get; set; }   

        public enum enStatus { Pending , Completed ,Refunded }
        public enStatus Status { get; set; }

        public MovieBooking MovieBooking { get; set; }
    }
}
