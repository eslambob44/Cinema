using CinamaDataAccessLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBusinessLayer.Services
{
    public interface IPaymentService
    {
        public Task<PaymentOrder> CreateOrder(FullMovieBookingDTO Booking,double Cost);
        public Task<PaymentOrder> GetOrder(string ID);
        public Task<PaymentOrder> CaptureOrder(string ID);
        public Task<bool> RefundOrder(string ID, double Amount);

        public string PaymentGateway { get; }
    }
}
