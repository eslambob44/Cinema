using Cenima_API_Later.Services;
using CenimaApiLayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cenima_API_Later
{


    public class TicketReportDTO
    {
        public long bookingID { get; set; }
        public string movieName { get; set; }
        public string seats { get; set; }
        public double amount { get; set; }
        public string posterPath { get; set; }
    }


    public class GlobalReportDTO
    {
        public int totalBookings { get; set; }
        public float totalRevenue { get; set; }
        public int activeShows { get; set; }
        public int totalUsers { get; set; }
    }

    public enum enDatePart { Day, Week, Month, Year }

    public class clsMovieBooking
    {

        static Utility.clsGeneralAPICalls
            GeneralAPICalls = new Utility.clsGeneralAPICalls(new Tokens(), clsUser.ExchangeRefreshToken);
        static private string MovieBookingRoute = @"/MovieBooking";

        static private string FullRoute { get; } = clsApiSettings.Route + MovieBookingRoute;


        static public async Task<(HttpStatusCode statuscode, ListContainer<TicketReportDTO> Ticket)>
            GetTicketReport(enDatePart DatePart = enDatePart.Day, string MovieName = null, int Page = 1)
        {
            string TicketsReportFullRoute = FullRoute;
            TicketsReportFullRoute += "/GetTicketsReportByPart";
            TicketsReportFullRoute += "?DatePart=" + DatePart;
            if (!string.IsNullOrEmpty(MovieName))
            {
                TicketsReportFullRoute += "&MovieName=" + MovieName;

            }
            TicketsReportFullRoute += "&Page=" + Page;
            var Result = await GeneralAPICalls.GetWithAuthentication(TicketsReportFullRoute);
            (HttpStatusCode statusCode, ListContainer<TicketReportDTO> TicketReports)
                EndResult;
            EndResult.statusCode = Result.StatusCode;
            if (Result.StatusCode == HttpStatusCode.OK)
            {
                ListContainer<TicketReportDTO> Tickets = JsonConvert.DeserializeObject<ListContainer<TicketReportDTO>>
                    (await Result.Response.Content.ReadAsStringAsync());
                EndResult.TicketReports = Tickets;
            }
            else
            {
                EndResult.TicketReports = null;
            }
            return EndResult;

        }

        static public async Task<(HttpStatusCode statusCode , GlobalReportDTO Report)>
            GetCinemaReport()
        {
            var Result = await GeneralAPICalls.GetWithAuthentication(FullRoute+"/GetCinemaReport");
            (HttpStatusCode statusCode, GlobalReportDTO Report) EndResult;
            EndResult.statusCode = Result.StatusCode;
            if(Result.StatusCode == HttpStatusCode.OK)
            {
                EndResult.Report = JsonConvert.DeserializeObject<GlobalReportDTO>
                    (await Result.Response.Content.ReadAsStringAsync());
            }
            else
                { EndResult.Report = null; }
            return EndResult;
        }

    }
}
