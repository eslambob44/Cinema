using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinemaBusinessLayer.Services;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;
using static clsMovieData;
using static clsSeatData;

namespace CinemaBusinessLayer
{
    public class clsMovieBooking
    {
        private readonly clsMovieBookingData _movieBookingData;
        private readonly IPaymentService paymentService;
        private readonly clsPaymentData paymentData;

        public clsMovieBooking(clsMovieBookingData MovieBookingData, IPaymentService paymentService, clsPaymentData PaymentData)
        {
            _movieBookingData = MovieBookingData;
            this.paymentService = paymentService;
            paymentData = PaymentData;
        }

        async public Task<(MovieBookingDTO? movieBooking, IdentityResult Result)> InitBooking(int CustomerID, long ShowTimeID)
        {
            if (CustomerID <= 0 || ShowTimeID <= 0)
            {
                return (null, IdentityResult.Failed(new IdentityError
                {
                    Description = "Invalid customerID or show time ID"
                }));
            }

            var Result = await _movieBookingData.InitBooking(CustomerID, ShowTimeID);
            return Result;
        }

        async public Task<MovieBookingDTO> GetBookingByID(long ID)
        {
            return await _movieBookingData.GetBookingByID(ID);
        }

        async public Task<bool> IsThisCustomerHasThisBooking(int CustomerID, long BookingID)
        {
            return await _movieBookingData.IsThisCustomerHasThisBooking(CustomerID, BookingID);
        }

        async public Task<IdentityResult> AddSeatToBooking(int CustomerID, long BookingID,
            short SeatID)
        {


            return await _movieBookingData.AddSeatToBooking(BookingID, SeatID);




        }


        async public Task<(IdentityResult Result, List<ShowTimeSeatDTO> Seats)>
            ListShowTimeSeats(long ShowTimeID)
        {
            return await _movieBookingData.ListShowTimeSeats(ShowTimeID);
        }

        private string GenerateBookingHash(MovieBookingDTO Booking, string Signiture)
        {
            if (Booking == null) return null;

            return Utility.clsCryptography.Hash(
                $"{Booking.Id}{Booking.BookingDate}{Booking.CustomerID}{string.Join(",", Booking.Seats)}" + Signiture);
        }

        async public Task<string> GenerateBookingConfirmationToken(long BookingID)
        {


            var Booking = await GetBookingByID(BookingID);
            if (Booking != null && Booking.Seats.Count() > 0 && Booking.Seats.Count() <= 5
                && Booking.Status == CinamaDataAccessLayer.Models.MovieBooking.enStatus.Pending)
            {
                return GenerateBookingHash(Booking, "Confirm");
            }
            else return null;
        }

        async public Task<PaymentOrder> CreatePayment(long BookingID, string Token)
        {


            var Booking = await GetFullMovieBookingByID(BookingID);
            if (Booking == null)
            {
                return null;
            }

            if (Token != GenerateBookingHash(Booking.Booking, "Confirm"))
            {
                return null;
            }

            var Cost = await _movieBookingData.GetBookingCost(BookingID);
            if (!Cost.Result.Succeeded)
                return null;

            if (Cost.Cost.Cost.Value <= 0)
            {
                return new PaymentOrder();
            }
            var Result = await paymentService.CreateOrder(Booking, Cost.Cost.Cost.Value);

            if (await paymentData.AddNewPayment(new PaymentDTO
            {
                OrderID = Result.ID,
                BookingID = BookingID,
                PaymentGateway = Result.PaymentGateway
            }))
                return Result;
            else return null;
        }


        async public Task<IdentityResult> CapturePayment(long BookingID)
        {
            var Payment = await paymentData.GetPayment(BookingID);
            double? Cost = null;
            if ((Payment == null || Payment.Status != CinamaDataAccessLayer.Models.Payment.enStatus.Pending)
                && (Cost = (await _movieBookingData.GetBookingCost(BookingID)).Cost?.Cost) == null)
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "404",
                    Description = "Can't find payment"
                });


            if (Cost >= 0 || Cost == null)
            {
                bool IsCheckedOut = true;
                if (Cost > 0 || Cost == null)
                {
                    var Result = await paymentService.CaptureOrder(Payment.OrderID);
                    IsCheckedOut = await paymentData.CapturePayment(Payment.OrderID, Payment.PaymentGateway,
                        Result.CaptureID, Result.Amount.Value);
                }
                if (IsCheckedOut)

                {
                    await _movieBookingData.ConfirmBooking(BookingID);
                    return IdentityResult.Success;
                }
                else return IdentityResult.Failed(new IdentityError
                {
                    Code = "400",
                    Description = "Can't capture payment"
                });
            }

            else
            {
                var PrevBooking = await _movieBookingData.GetPrevBooking(BookingID);
                if (PrevBooking == null )
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Code = "404",
                        Description = "Can't refund"
                    });
                }

                var Result = await Refund(PrevBooking, true ,Cost: -Cost );
                if (Result.Succeeded)
                {
                    await _movieBookingData.ConfirmBooking(BookingID);
                    return IdentityResult.Success;
                }
                else return Result;
            }












        }

        async public Task<MovieDTO> GetMovieByBookingID(long BookingID)
        {
            return await _movieBookingData.GetMovieByBookingID(BookingID);
        }

        async public Task<(IdentityResult Result, MovieBookingCost Cost)> GetBookingCost(long BookingID)
        {


            return await _movieBookingData.GetBookingCost(BookingID);
        }


        async public Task<List<SeatDTO>> ListBookingSeats(long BookingID)
        {


            return await _movieBookingData.ListBookingSeats(BookingID);
        }

        async public Task<IdentityResult> RemoveSeatFromBooking(long BookingID, short SeatID)
        {

            return await _movieBookingData.RemoveSeatFromBooking(BookingID, SeatID);
        }



        async public Task<IdentityResult> CancelBooking(long BookingID
            , string Token = null, bool FullRefund = false, bool WithoutToken = false)
        {


            var Booking = await GetBookingByID(BookingID);

            if (Booking == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "404",
                    Description = "Can't find booking!"
                });
            }

            if (Booking.Status == MovieBooking.enStatus.Completed
                || Booking.Status == MovieBooking.enStatus.Stopped)
            {
                bool IsValidToken = (WithoutToken || GenerateBookingHash(Booking, "Cancel") == Token);
                if (!IsValidToken)
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Invalid Token"
                    });





                var RefundResult = await Refund(Booking, FullRefund);
                if (!RefundResult.Succeeded) return RefundResult;

            }





            return await _movieBookingData.CancelBooking(BookingID, FullRefund);


        }

        async public Task<IdentityResult> Refund(MovieBookingDTO Booking, bool FullRefund, bool IsPrev = false , double? Cost = null)
        {



            

            var Payment = await paymentData.GetPayment(Booking.Id);
            if ((Payment == null
                || (Payment.Status != CinamaDataAccessLayer.Models.Payment.enStatus.Completed
                && Payment.Status != CinamaDataAccessLayer.Models.Payment.enStatus.Refunded))
                && Booking.Cost != 0)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "400",
                    Description = "Invalid payment"
                });
            }

            if (Booking.Cost.Value != 0)
            {


                double? RefundAmount;
                if (FullRefund) RefundAmount = Payment.Amount;
                else RefundAmount = await _movieBookingData.GetRefundValueIfCancelBooking(Booking.Id, FullRefund, false);
                if (Cost != null && Cost.Value != 0)
                {
                    if (RefundAmount <= Cost)
                    {
                        Cost -= RefundAmount;
                        if (Cost <= 0) Cost = null;
                    }
                    else
                    {
                        RefundAmount = Cost.Value;
                        Cost = null;
                    }
                }
                if (RefundAmount == null) return IdentityResult.Failed(new IdentityError
                {
                    Code = "404",
                    Description = "can't calculate refund value"
                });
                if (RefundAmount > 0)
                {
                    BackgroundJob.Enqueue<IPaymentService>((p) => p.RefundOrder(Payment.CheckoutID, RefundAmount.Value));
                    if (!await paymentData.Refund(Payment.CheckoutID, RefundAmount.Value))
                        
                     return IdentityResult.Failed(new IdentityError
                    {
                        Description = "can't refund",
                        Code = "404"
                    });

                }
               
            }
            var PrevBooking = await _movieBookingData.GetPrevBooking(Booking.Id);
            if (PrevBooking != null)
            {

                await Refund(PrevBooking, FullRefund, true, Cost);

            }


            return IdentityResult.Success;


        }

        async public Task<string> GenerateCancelToken(long BookingID)
        {

            var Booking = await GetFullMovieBookingByID(BookingID);
            if (Booking == null) return null;

            if ((Booking.Booking.Status != MovieBooking.enStatus.Completed && Booking.Booking.Status != MovieBooking.enStatus.Pending) &&
                Booking.Start.CompareTo(DateTime.Now) != 1) return null;
            return GenerateBookingHash(Booking.Booking, "Cancel");
        }



        async public Task<List<FullMovieBookingDTO>> ListMovieBooking(int CustomerID)
        {
            return await _movieBookingData.ListCustomerBookings(CustomerID);
        }

        async public Task<double?> GetRefundValueIfCancelBooking
            (long BookingID, bool FullRefund = false)
        {

            return await _movieBookingData.GetRefundValueIfCancelBooking(BookingID, FullRefund);
        }
        public async Task<FullMovieBookingDTO> GetFullMovieBookingByID
            (long BookingID)
        {
            return await _movieBookingData.GetFullMovieBookingByID(BookingID);
        }

        public async Task<int?> GetCustomerID(long BookingID)
        {
            return await _movieBookingData.GetCustomerID(BookingID);
        }

        public async Task<ListContainer<TicketReportDTO>> GetTicketReport(DateTime DateFrom, DateTime DateTo, string MovieName = null, short Page = 1)
        {
            if (DateFrom.Date > DateTo.Date) return null;
            return await _movieBookingData.GetTicketReport(DateFrom, DateTo, MovieName, Page);
        }
        public async Task<ReportDTO> GetCinemaReport()
        {
            return await _movieBookingData.GetCinemaReport();
        }


        public async Task TimeoutPendingBooking(long BookingID)
        {
            await _movieBookingData.TimeoutPendingBooking(BookingID);
        }
        /// <summary>
        /// Important , do not call this function outside hangfire
        /// </summary>
        /// <param name="BookingID"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task RefundStoppedBooking(long BookingID)
        {
            var Status = await _movieBookingData.GetBookingStatus(BookingID);
            if (Status != MovieBooking.enStatus.Stopped) return;
            var Result = await CancelBooking(BookingID, Token: null, FullRefund: true, WithoutToken: true);
            if (!Result.Succeeded)
                throw new InvalidOperationException("Can't refund");
        }

        public async Task<(MovieBookingDTO Booking, IdentityResult Result)> InitMovedBooking(long PrevBooking
            , long ShowTime = -1)
        {
            return await _movieBookingData.InitMovedBooking(PrevBooking, ShowTime);
        }
    }
}
