using CinamaDataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Data
{

    public class PaymentDTO
    {
        public string OrderID { get; set; }
        public long BookingID { get; set; }
        public string CheckoutID { get; set; }
        public double? Amount { get; set; }
        public string PaymentGateway { get; set; }
       
        public Payment.enStatus Status { get; set; }

    }
    public class clsPaymentData
    {
        private readonly ApplicationDbContext _context;

        public clsPaymentData(ApplicationDbContext context )
        {
            this._context = context;
        }

        public async Task<bool> AddNewPayment(PaymentDTO PaymentDTO)
        {
            Payment payment = new Payment
            {
                PaymentGateway = PaymentDTO.PaymentGateway,
                OrderID = PaymentDTO.OrderID,
                BookingID = PaymentDTO.BookingID,
                Status= Payment.enStatus.Pending

            };

            _context.Payments.Add( payment );
            var Result = await _context.SaveChangesAsync();
            return Result > 0;

        }
        public async Task<bool> CapturePayment(string OrderID , string PaymentGateway,string CheckoutID , double Amount)
        {
            try
            {
                var Result = await _context.Payments.Where(p => p.OrderID == OrderID && p.PaymentGateway == PaymentGateway)
                    .ExecuteUpdateAsync(s => s.SetProperty(s => s.CheckoutID, CheckoutID).SetProperty(s => s.Amount, Amount)
                    .SetProperty(s => s.Status, Payment.enStatus.Completed));
                return Result > 0;
            }catch  (Exception ex)
            {
                return false;
            }
            return false;
        }

        public async Task<bool> Refund(string CheckoutID, double RefundAmount)
        {

            var Result = await _context.Payments.Where(p => p.CheckoutID == CheckoutID && (p.Status == Payment.enStatus.Completed
            || p.Status == Payment.enStatus.Refunded))
                    .ExecuteUpdateAsync(s => s.SetProperty(s => s.Status, Payment.enStatus.Refunded)
                    .SetProperty(s => s.RefundAmount, s =>
                    (s.RefundAmount == null) ? RefundAmount : s.RefundAmount + RefundAmount
                    ));
                return Result > 0;
            

                
        }

        public async Task<PaymentDTO> GetPayment(long BookingID)
        {
            var Payment = await _context.Payments.Where(p => p.BookingID == BookingID)
                .Select(p => new PaymentDTO
                {
                    BookingID = p.BookingID,
                    Amount = p.Amount,
                    Status = p.Status,
                    CheckoutID = p.CheckoutID,
                    OrderID = p.OrderID,
                    PaymentGateway = p.PaymentGateway
                }).FirstOrDefaultAsync();
            return Payment;
        }
        public async Task<PaymentDTO> GetPayment(string OrderID,string PaymentGateway)
        {
            var Payment = await _context.Payments.Where(p => p.OrderID == OrderID&& p.PaymentGateway==PaymentGateway)
                .Select(p => new PaymentDTO
                {
                    BookingID = p.BookingID,
                    Amount = p.Amount,
                    Status = p.Status,
                    CheckoutID = p.CheckoutID,
                    OrderID = p.OrderID,
                    PaymentGateway = p.PaymentGateway
                }).FirstOrDefaultAsync();
            return Payment;
        }


    }
}
