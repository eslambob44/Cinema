using Cenima_API_Later.Services;
using CenimaApiLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace Cenima_API_Later
{

    public class SeatDTO
    {
        public enum enIsLocked { Available = 1, LockedForMaintinance = 2, LockedForRepair = 3 }
        public short SeatID { get; set; }
        [dtIgnore]
        public string SeatRow { get; set; }
        public byte SeatType { get; set; }
        [dtIgnore]
        public byte IsLocked { get; set; }
        [dtIgnore]
        public byte SeatNumber { get; set; }
        [JsonIgnore]
        [dtColumnName("Seat Availability")]
        public enIsLocked IsLockedEnum
        {
            get { return (enIsLocked)IsLocked; }
            set { IsLocked = (byte)value; }
        }

        [JsonIgnore]
        public string SeatName
        {
            get { return SeatRow + SeatNumber; }
        }

    }
    public class clsSeat
    {
        static private string SeatRoute = @"/Seat";

        static private string FullRoute { get; } = clsApiSettings.Route + SeatRoute;

        static Utility.clsGeneralAPICalls GeneralAPICalls 
            = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);

        static public async Task<(HttpStatusCode StatusCode, SeatDTO Seat)> GetSeat(short SeatID)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithoutAuthentication(FullRoute + $"/GetSeatByID/{SeatID}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    SeatDTO Seat = JsonConvert.DeserializeObject<SeatDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Seat);
                }
            }

            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode StatusCode, SeatDTO Seat)> GetSeat(string SeatFullName)
        {
            var ResponseTupel = await GeneralAPICalls.GetWithoutAuthentication(FullRoute + $"/GetSeatByName/{SeatFullName}");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    SeatDTO Seat = JsonConvert.DeserializeObject<SeatDTO>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Seat);
                }
            }

            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<(HttpStatusCode StatusCode, List<SeatDTO> Seats)> ListSeats()
        {
            var ResponseTupel = await GeneralAPICalls.ListWithoutAuthentication(FullRoute + $"/ListSeats");
            var Response = ResponseTupel.Response;
            if (Response != null)
            {
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    List<SeatDTO> Seats = JsonConvert.DeserializeObject<List<SeatDTO>>(await Response.Content.ReadAsStringAsync());
                    return (HttpStatusCode.OK, Seats);
                }
            }

            return (ResponseTupel.StatusCode, null);
        }

        static public async Task<HttpStatusCode> UpdateSeatType(short SeatID, byte SeatTypeID)

        {
            var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication<Object>(FullRoute+$"UpdateSeatType/{SeatID}/{SeatTypeID}", null);
            return ResponseTupel.StatusCode;
        }

        static public async Task<HttpStatusCode> UpdateSeatAvailability(short SeatID, SeatDTO.enIsLocked IsLocked)

        {
            if (IsLocked != SeatDTO.enIsLocked.LockedForRepair)
            {
                var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication<Object>(FullRoute + $"/UpdateSeatAvailability/{SeatID}/{(byte)IsLocked}", null);
                return ResponseTupel.StatusCode;
            }
            else
            {
                var ResponseTupel = await GeneralAPICalls.UpdateWithAuthentication(FullRoute + $"/UrgentSeatLock"
                    , new { SeatID = SeatID, DateFrom = DateTime.Now, DateTo = DateTime.Now.AddDays(3) });
                return ResponseTupel.StatusCode;
            }
           
        }

        

    }
}
