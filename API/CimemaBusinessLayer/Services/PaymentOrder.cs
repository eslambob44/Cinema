using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBusinessLayer.Services
{
    public  class PaymentOrder
    {
        public string ID { get; set; }
        public string Status { get; set; }
        public string ApprovalLink { get; set; }
        public string PaymentGateway { get; set; }
        public string CaptureID { get; set; }
        public double? Amount { get; set; }
    }
}
