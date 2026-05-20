using API_Layer.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Utility;

namespace API_Layer.API_Calls
{
    public class SeatDTO
    {
        public short SeatID { get; set; }
        public string SeatRow { get; set; }
        public byte SeatType { get; set; }
        public byte IsLocked { get; set; }
        public byte SeatNumber { get; set; }

    }

    public class MovieBookingCostDTO
    {
        public double? Cost { get; set; }
        public double? DiscountPercentage { get; set; }
    }
    public class ShowTimeSeatDTO
    {
        public short SeatId { get; set; }
        public byte SeatNumber { get; set; }
        public char SeatRow { get; set; }
        public string SeatType { get; set; }
        public enum enStatus { Available = 1, Locked = 2, Pending = 3, Booked = 4 , Stopped = 5 }
        public enStatus Status { get; set; }
    }

    public class PaymentOrder
    {
        public string ID { get; set; }
        public string Status { get; set; }
        public string ApprovalLink { get; set; }
        public string PaymentGateway { get; set; }
        public string CaptureID { get; set; }
        public double? Amount { get; set; }
    }

    public class MovieBookingDTO
    {

        public long Id { get; set; }
        public int CustomerID { get; set; }
        public long ShowTimeID { get; set; }

        public enum enStatus { Pending, Completed, Canceled, Timeout, Moving,Stopped }
        public enStatus Status { get; set; }
        public DateTime BookingDate { get; set; }
        public double? Cost { get; set; }
        public int? DiscountID { get; set; }

        public IEnumerable<SeatDTO> Seats { get; set; } = new List<SeatDTO>();
    }

    public class FullMovieBookingDTO
    {
        public MovieBookingDTO Booking { get; set; }
        public MovieDTO Movie { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public class InitMovedBookingReqeust
    {
        public long PrevBookingID { get; set; }
        public long ShowTimeID { get; set; } = -1;
    }
    public class clsMovieBooking
    {

        static clsGeneralAPICalls GeneralAPICalls =
            new clsGeneralAPICalls(new JwtToken(), clsCustomer.Refresh);

        static string BaseURL = APISettings.BaseURL + "MovieBooking/";

        static public async Task<APIResponse<MovieBookingDTO>> InitBooking(long ShowTimeID)
        {
            var Result = await GeneralAPICalls.AddWithAuthentication($"{BaseURL}InitBooking", ShowTimeID.ToString());
            APIResponse<MovieBookingDTO> response = new APIResponse<MovieBookingDTO>();
            response.StatusCode = Result.StatusCode;
            if (response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                response.Result = JsonConvert.DeserializeObject<MovieBookingDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {

            }
                return response;
        }

        static public async Task<APIResponse<MovieBookingDTO>> GetBookingByID(long BookingID)
        {
            var Result = await GeneralAPICalls.GetWithAuthentication($"{BaseURL}GetBookingByID/{BookingID}");
            APIResponse<MovieBookingDTO> response = new APIResponse<MovieBookingDTO>();
            response.StatusCode = Result.StatusCode;
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Result = JsonConvert.DeserializeObject<MovieBookingDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse> AddSeatToBooking(long BookingID, short SeatID)
        {
            var Result = await GeneralAPICalls.AddWithAuthentication($"{BaseURL}AddSeatToBooking"
                 , new { BookingID = BookingID, SeatID = SeatID });
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse<List<ShowTimeSeatDTO>>> ListShowTimeSeats
            (long ShowTimeID)
        {
            var Result = await GeneralAPICalls.GetWithAuthentication($"{BaseURL}ListShowTimeSeats/{ShowTimeID}");

            var response = new APIResponse<List<ShowTimeSeatDTO>>();
            response.StatusCode = Result.StatusCode;
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Result = JsonConvert.DeserializeObject<List<ShowTimeSeatDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;

        }

        static public async Task<APIResponse> SendBookingConfirmationEmail(long BookingID)
        {
            var Result = await GeneralAPICalls.GetWithAuthentication
                ($"{BaseURL}SendBookingConfirmationEmail/{BookingID}");
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse<PaymentOrder>> CreatePayment(long BookingID  , string Token)
        {
            var Result = await GeneralAPICalls.AddWithAuthentication
                ($"{BaseURL}CreatePayment" , new { BookingID = BookingID , Token = Token });
            var response = new APIResponse<PaymentOrder>();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode== System.Net.HttpStatusCode.OK)
            {
                response.Result  = JsonConvert.DeserializeObject<PaymentOrder>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse> CapturePayment(long BookingID)
        {
            var Result = await GeneralAPICalls.UpdateWithAuthentication<string>($"{BaseURL}CapturePayment/{BookingID}",null);
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task <APIResponse<MovieBookingCostDTO>>
            GetBookingCost(long BookingID)
        {
            var Result = await GeneralAPICalls.GetWithAuthentication($"{BaseURL}GetBookingCost/{BookingID}");
            var response = new APIResponse <MovieBookingCostDTO>();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Result = JsonConvert.DeserializeObject<MovieBookingCostDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }
        static public async Task<APIResponse> RemoveSeatFromBooking(long BookingID , short SeatID)
        {
            var Result = await GeneralAPICalls.DeleteWithAuthentication
                ($"{BaseURL}RemoveSeatFromBooking/{BookingID}/{SeatID}");
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if(Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse> CancelBooking (long BookingID ,string Token = "", bool FullRefund = false)
        {
            var Result = await GeneralAPICalls.UpdateWithAuthentication(
                $"{BaseURL}CancelBooking", new {BookingID,FullRefund,Token});
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if(Result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse<List<FullMovieBookingDTO>>> ListCustomerMovieBookings()
        {
            var Result = await GeneralAPICalls.GetWithAuthentication
                ($"{BaseURL}ListCustoemrMovieBooking");
            var response = new APIResponse<List<FullMovieBookingDTO>>();
            response.StatusCode = Result.StatusCode;
            if(response .StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Result = JsonConvert.DeserializeObject<List<FullMovieBookingDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {

                try
                {
                    response.Messages.Add(await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            return response;
        }

        static public async Task<APIResponse> GetCancellationToken(long BookingID,bool FullRefund = false)
        {
            string URL = $"{BaseURL}GetCancellationBookingToken/{BookingID}";
            if (FullRefund)
                URL += $"?FullRefund={FullRefund}";
            var Result = await GeneralAPICalls.GetWithAuthentication(URL);
            var response = new APIResponse();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                try
                {
                    response.Messages.Add(
                        await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }
            
            return response;
        }

        static public async Task<APIResponse<MovieBookingDTO>> InitMovedBooking(InitMovedBookingReqeust request)
        {
            var Result = await GeneralAPICalls.AddWithAuthentication<InitMovedBookingReqeust>
                ($"{BaseURL}InitMovedBooking",request);
            var response = new APIResponse<MovieBookingDTO>();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                
                response.Result = JsonConvert.DeserializeObject<MovieBookingDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(
                        await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }

            return response;
        }

        static public async Task<APIResponse<List<SeatDTO>>>
            ListBookingSeats(long BookingID)
        {
            var Result = await GeneralAPICalls.
                GetWithAuthentication($"{BaseURL}ListBookingSeats/{BookingID}");
            var response = new APIResponse<List<SeatDTO>>();
            response.StatusCode = Result.StatusCode;
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.Result = JsonConvert.DeserializeObject<List<SeatDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
            {
                try
                {
                    response.Messages.Add(
                        await Result.Response.Content.ReadAsStringAsync());
                }
                catch (Exception ex) { }
            }

            return response;
        }
        

    }
}
