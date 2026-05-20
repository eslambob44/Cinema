using Azure;
using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static clsMovieData;
using static clsSeatData;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace CinamaDataAccessLayer.Data
{
    public class ShowTimeSeatDTO
    {
        public short SeatId { get; set; }
        public byte SeatNumber { get; set; }
        public char SeatRow { get; set; }
        public string SeatType { get; set; }
        public enum enStatus { Available = 1, Locked = 2, Pending = 3, Booked = 4 }
        public enStatus Status { get; set; }
    }

    public class TicketReportDTO
    {
        public long BookingID { get; set; }
        public string MovieName { get; set; }
        public string Seats { get; set; }
        public decimal Amount { get; set; }
        public string PosterPath { get; set; }
    }

    public class MovieBookingCost
    {
        public double? Cost { get; set; }
        public double? DiscountPercentage { get; set; }
    }
    public class MovieBookingDTO
    {

        public long Id { get; set; }
        public int CustomerID { get; set; }
        public long ShowTimeID { get; set; }


        public MovieBooking.enStatus Status { get; set; }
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

    public class ReportDTO
    {
        public long TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveShows { get; set; }
        public long TotalUsers { get; set; }
    }
    public class clsMovieBookingData
    {
        private readonly ApplicationDbContext _Context;

        public clsMovieBookingData(ApplicationDbContext dbContext)
        {
            this._Context = dbContext;
        }

        public async Task<(MovieBookingDTO? movieBooking, IdentityResult Result)> InitBooking(int CustomerID, long ShowTimeID)
        {
            try
            {
                var Result = ((await _Context.Database.SqlQuery<decimal>
                    ($"EXEC SP_InitMovieBooking @CustomerID = {CustomerID} , @ShowTimeID = {ShowTimeID} ")
                    .ToListAsync()).FirstOrDefault());

                if (Result != 0)
                {
                    MovieBookingDTO movieBooking = new MovieBookingDTO
                    {
                        CustomerID = CustomerID,
                        ShowTimeID = ShowTimeID,
                        BookingDate = DateTime.Now,
                        Cost = null,
                        DiscountID = null,
                        Seats = null,
                        Id = (int)Result,
                        Status = MovieBooking.enStatus.Pending
                    };
                    return (movieBooking, IdentityResult.Success);
                }


            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)

                    return (null, IdentityResult.Failed(new IdentityError
                    {
                        Description = ex.Message
                    }));
            }
            catch (Exception ex)
            {

            }
            return (null, IdentityResult.Failed(new IdentityError
            {
                Description = "can't init booking"
            }));
        }

        public async Task<MovieBookingDTO> GetBookingByID(long ID)
        {
            var Booking = await _Context.MovieBookings.
                Where(m => m.Id == ID)
                .Select(m => new MovieBookingDTO
                {
                    CustomerID = m.CustomerID,
                    ShowTimeID = m.ShowTimeID,
                    BookingDate = m.BookingDate,
                    Cost = m.Cost,
                    DiscountID = m.DiscountID,
                    Id = m.Id,
                    Seats = m.Seats.Select(s => new SeatDTO
                    {
                        IsLocked = s.IsLocked,
                        SeatID = s.SeatId,
                        SeatNumber = s.SeatNumber,
                        SeatRow = s.SeatRow,
                        SeatType = s.SeatType
                    }),
                    Status = m.Status

                }).FirstOrDefaultAsync();
            return Booking;
        }

        public async Task<bool> IsThisCustomerHasThisBooking(int CustomerID, long BookingID)
        {
            bool Result = await _Context.MovieBookings.AnyAsync
                (b => b.CustomerID == CustomerID && b.Id == BookingID);
            return Result;
        }

        public async Task<IdentityResult> AddSeatToBooking(long BookingID, short SeatID)
        {
            try
            {
                var Result = (await _Context.Database.SqlQuery<decimal>
                    ($"Exec SP_AddSeatToMovieBooking @MovieBookingID = {BookingID} , @SeatID = {SeatID}")
                    .ToListAsync()).FirstOrDefault();
                if (Result > 0)
                {
                    return IdentityResult.Success;
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                    return IdentityResult.Failed(new IdentityError()
                    {
                        Description = ex.Message
                    });
            }
            return IdentityResult.Failed(new IdentityError
            {
                Description = "Can't add seat"
            });

        }

        public async Task<(IdentityResult Result, List<ShowTimeSeatDTO>? Seats)>
            ListShowTimeSeats(long ShowTimeID)
        {
            try
            {
                var Result = await _Context.Database.SqlQuery<ShowTimeSeatDTO>
                    ($"EXEC SP_ListShowTimeSeats @ShowTimeID = {ShowTimeID}")
                    .ToListAsync();
                if (Result != null)
                    return (IdentityResult.Success, Result);


            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                {
                    return (IdentityResult.Failed(new IdentityError
                    {
                        Description = ex.Message
                    }), null);
                }
            }


            return (IdentityResult.Failed(new IdentityError
            {
                Description = "Can't list Seats"
            }), null);
        }

        public async Task<IdentityResult> ConfirmBooking(long BookingID)
        {
            try
            {
                int Result = await _Context.Database
                    .ExecuteSqlAsync($"EXEC SP_ConfirmBooking @BookingID = {BookingID}");
                if (Result > 0) return IdentityResult.Success;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                    return IdentityResult.Failed(new IdentityError
                    { Description = ex.Message });
            }
            catch (Exception ex)
            {

            }

            return (IdentityResult.Failed(new IdentityError
            {
                Description = "Can't confirm booking"
            }));
        }

        public async Task<MovieDTO> GetMovieByBookingID(long BookingID)
        {
            var Movie = await _Context.MovieBookings.
                Where(m => m.Id == BookingID)
                .Select(m => new MovieDTO
                {
                    MovieID = m.ShowTime.Movie.MovieId,
                    AgeRating = m.ShowTime.Movie.AgeRating,
                    Description = m.ShowTime.Movie.Description,
                    DurationMinutes = m.ShowTime.Movie.DurationMinutes,
                    Genras = m.ShowTime.Movie.MovieGenras
                    .Select(g => g.Genra.GenraName).ToArray(),
                    Name = m.ShowTime.Movie.Name,
                    PosterPath = m.ShowTime.Movie.PosterPath,
                    Rating = m.ShowTime.Movie.Rating,
                    ReleaseDate = m.ShowTime.Movie.ReleaseDate.ToDateTime(new TimeOnly())
                }).FirstOrDefaultAsync();

            return Movie;
        }




        public async Task<(IdentityResult Result, MovieBookingCost Cost)>
            GetBookingCost(long BookingID)
        {
            try
            {
                MovieBookingCost Result = (await _Context.Database.SqlQuery<MovieBookingCost>
                    ($"Exec SP_CalculateBookingCost @BookingID = {BookingID}")
                    .ToListAsync()).FirstOrDefault();
                if (Result != null)
                {
                    return (IdentityResult.Success, Result);
                }
                else
                {
                    return (IdentityResult.Failed(new IdentityError
                    {
                        Code = "404",
                        Description = "Can't find booking"
                    }), null);
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                {
                    return (IdentityResult.Failed(new IdentityError
                    {
                        Description = ex.Message
                    }), null);
                }
            }
            catch (Exception ex)
            {

            }

            return (IdentityResult.Failed(new IdentityError
            {
                Description = "can't get cost"
            }), null);
        }

        public async Task<List<SeatDTO>> ListBookingSeats(long BookingID)
        {
            var Result = await _Context.MovieBookingSeats.Where(m => m.MovieBookingID == BookingID )
                .Select(m => new SeatDTO
                {
                    IsLocked = m.Seat.IsLocked,
                    SeatID = m.SeatID,
                    SeatNumber = m.Seat.SeatNumber,
                    SeatRow = m.Seat.SeatRow,
                    SeatType = m.Seat.SeatType
                }).ToListAsync();

            return Result;
        }

        public async Task<IdentityResult> RemoveSeatFromBooking(long BookingID, short SeatID)
        {
            try
            {
                var Result = await _Context.Database.ExecuteSqlAsync
                    ($"EXEC SP_RemoveSeatFromBooking @BookingID= {BookingID},@SeatID = {SeatID}");
                if (Result > 0)
                    return IdentityResult.Success;

            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                    return IdentityResult.Failed(new IdentityError { Description = ex.Message });
            }
            catch (Exception ex) { }

            return IdentityResult.Failed(new IdentityError { Description = "Can't remove seat" });
        }
        public async Task<IdentityResult> CancelBooking(long BookingID, bool FullRefund = false)
        {
            try
            {
                var Result = await _Context.Database.ExecuteSqlAsync
                    ($"EXEC SP_CancelBooking @BookingID = {BookingID} , @FullRefund = {FullRefund}");
                if (Result > 0)
                    return IdentityResult.Success;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number > 50000)
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = ex.Message
                    });
            }
            catch (Exception ex) { }
            return IdentityResult.Failed(new IdentityError { Description = "Can't cancel booking" });
        }



        public async Task<List<FullMovieBookingDTO>> ListCustomerBookings
            (int CustomerID)
        {
            var Result = await _Context.MovieBookings.AsNoTracking()
                .Where(b => b.CustomerID == CustomerID && (b.Status == MovieBooking.enStatus.Completed
                || b.Status == MovieBooking.enStatus.Pending || b.Status == MovieBooking.enStatus.Stopped))
                .Select(b =>
                new FullMovieBookingDTO
                {
                    Movie = new MovieDTO
                    {
                        AgeRating = b.ShowTime.Movie.AgeRating,
                        Description = b.ShowTime.Movie.Description,
                        DurationMinutes = b.ShowTime.Movie.DurationMinutes,
                        Genras = b.ShowTime.Movie.MovieGenras.Select(g => g.Genra.GenraName).ToArray(),
                        MovieID = b.ShowTime.Movie.MovieId,
                        Name = b.ShowTime.Movie.Name,
                        PosterPath = b.ShowTime.Movie.PosterPath,
                        Rating = b.ShowTime.Movie.Rating,
                        ReleaseDate = b.ShowTime.Movie.ReleaseDate.ToDateTime(new TimeOnly())
                    },
                    Booking = new MovieBookingDTO
                    {
                        BookingDate = b.BookingDate,
                        Cost = b.Cost,
                        CustomerID = CustomerID,
                        DiscountID = b.DiscountID,
                        Id = b.Id,
                        Seats = b.Seats.Select(s => new SeatDTO
                        {
                            IsLocked = s.IsLocked,
                            SeatID = s.SeatId,
                            SeatNumber = s.SeatNumber,
                            SeatRow = s.SeatRow,
                            SeatType = s.SeatType
                        }),
                        ShowTimeID = b.ShowTimeID,
                        Status = b.Status
                    },
                    Start = b.ShowTime.Start,
                    End = b.ShowTime.End

                }).OrderByDescending(b => b.Booking.BookingDate).ToListAsync();
            return Result;
        }

        public async Task<double?> GetRefundValueIfCancelBooking(long BookingID, bool IsFullRefund = false , bool GetPrevRefund = true)
        {
            var Result = await _Context.Database.SqlQuery<double?>
                ($"SELECT dbo.CalculateRefund ({BookingID},{IsFullRefund},{GetPrevRefund}) as Value")
                .FirstOrDefaultAsync();

            if (Result != null)
            {
                Result = Result * 100;
                Result = (int)Result;
                Result = Result / 100;
            }
            return Result;
        }


        public async Task<FullMovieBookingDTO> GetFullMovieBookingByID
            (long BookingID)
        {
            var Booking = await _Context.MovieBookings.Where(b => b.Id == BookingID)
                .Select(b =>
                new FullMovieBookingDTO
                {
                    Movie = new MovieDTO
                    {
                        AgeRating = b.ShowTime.Movie.AgeRating,
                        Description = b.ShowTime.Movie.Description,
                        DurationMinutes = b.ShowTime.Movie.DurationMinutes,
                        Genras = b.ShowTime.Movie.MovieGenras.Select(g => g.Genra.GenraName).ToArray(),
                        MovieID = b.ShowTime.Movie.MovieId,
                        Name = b.ShowTime.Movie.Name,
                        PosterPath = b.ShowTime.Movie.PosterPath,
                        Rating = b.ShowTime.Movie.Rating,
                        ReleaseDate = b.ShowTime.Movie.ReleaseDate.ToDateTime(new TimeOnly())
                    },
                    Booking = new MovieBookingDTO
                    {
                        BookingDate = b.BookingDate,
                        Cost = b.Cost,
                        CustomerID = b.CustomerID,
                        DiscountID = b.DiscountID,
                        Id = b.Id,
                        Seats = b.Seats.Select(s => new SeatDTO
                        {
                            IsLocked = s.IsLocked,
                            SeatID = s.SeatId,
                            SeatNumber = s.SeatNumber,
                            SeatRow = s.SeatRow,
                            SeatType = s.SeatType
                        }),
                        ShowTimeID = b.ShowTimeID,
                        Status = b.Status
                    },
                    Start = b.ShowTime.Start,
                    End = b.ShowTime.End

                }).FirstOrDefaultAsync();
            return Booking;
        }

        public async Task<int?> GetCustomerID(long BookingID)
        {
            var CustomerID = await _Context.MovieBookings.Where(b => b.Id == BookingID)
                .Select(b => b.CustomerID).FirstOrDefaultAsync();
            return CustomerID;
        }

        public enum enDatePart { Day, Week, Month, Year }
        public async Task<Utility.ListContainer<TicketReportDTO>> GetTicketReport(DateTime DateFrom, DateTime DateTo
            , string MovieName = null, short Page = 1)
        {
            if (Page == 0) Page = 1;
            DateFrom = DateFrom.Date;
            DateTo = DateTo.Date;
            var TotalCount = new Microsoft.Data.SqlClient.SqlParameter("@TotalCount", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };
            var TotalPages = new Microsoft.Data.SqlClient
                .SqlParameter("@TotalPages", SqlDbType.SmallInt)
            {
                Direction = ParameterDirection.Output
            };

            var Report = await _Context.Database.SqlQuery<TicketReportDTO>
                ($"EXEC SP_GetTicketReport @DateFrom = {DateFrom} , @DateTo = {DateTo} , @MovieName = {MovieName},@Page = {Page},@TotalCount = {TotalCount} OUTPUT , @TotalPages = {TotalPages} OUTPUT").ToListAsync();

            var Result = new Utility.ListContainer<TicketReportDTO>()
            {
                Page = Page,
                TotalPages = (int)(short)TotalPages.Value,
                TotalResults = (int)(long)TotalCount.Value,
                Results = Report
            };

            return Result;
        }

        public async Task<ReportDTO> GetCinemaReport()
        {
            var Report = (await _Context.Database.SqlQuery<ReportDTO>
                ($"EXEC SP_GetReport").ToListAsync()).FirstOrDefault();
            return Report;

        }

        public async Task TimeoutPendingBooking(long BookingID)
        {

            await _Context.Database.
                ExecuteSqlAsync($"EXEC SP_TimeoutPendingBooking @BookingID = {BookingID}");
                
        }

        public async Task<MovieBooking.enStatus> GetBookingStatus(long BookingID)
        {
            return await _Context.MovieBookings.Where(b => b.Id == BookingID)
                .Select(b => b.Status).FirstOrDefaultAsync();
        }

        public async Task<(MovieBookingDTO MovieBooking, IdentityResult Result)> InitMovedBooking
            (long PrevBooking,long ShowTimeID=-1)
        {
            var Result = await _Context.MovieBookings.Where
                (b => b.Id == PrevBooking && b.Status == MovieBooking.enStatus.Stopped
                &&(ShowTimeID ==-1 || b.ShowTime.Movie==_Context.ShowTimes.Where(s=>s.Id==ShowTimeID).Select(s=>s.Movie).FirstOrDefault())
                )
                .Select(b => new { BookingID = b.Id, CustomerID = b.CustomerID, ShowTimeID = b.ShowTimeID }).FirstOrDefaultAsync();
            if (Result == null) return (null, IdentityResult.Failed(new IdentityError
            {
                Code = "404",
                Description = "the booking is either non stopped or not found"
            }));

            IdentityResult IResult = new IdentityResult();


            using (var Transaction = _Context.Database.BeginTransaction())
            {
                try
                {
                    var InitBookingResult = await InitBooking(Result.CustomerID, (ShowTimeID==-1)?Result.ShowTimeID:ShowTimeID);
                    if (!InitBookingResult.Result.Succeeded)
                    {
                        IResult = InitBookingResult.Result;
                        throw new Exception(InitBookingResult.Result.Errors.FirstOrDefault()?.Description);
                    }

                    var Record = new MovedMovieBooking()
                    {
                        PrevBookingID = PrevBooking,
                        NewBookingID = InitBookingResult
                        .movieBooking.Id
                    };

                      _Context.MovedMovieBookings
                        .Add(Record);
                    var IsAdded = await _Context.SaveChangesAsync();
                    if (Record.ID <= 0)

                    {
                        IResult = IdentityResult.Failed(new IdentityError
                        {
                            Description = "can't link bookings"
                        });
                        throw new Exception("can't link bookings");
                    }

                    var Seats = await _Context.MovieBookingSeats
                        .Where(s => s.MovieBookingID == PrevBooking && s.Seat.IsLocked == 1)
                        .Select(s => s.Seat)
                        .ToListAsync();

                    _Context.MovieBookingSeats.AddRange(Seats.Select(s => new MovieBookingSeats
                    {
                        MovieBookingID = Record.NewBookingID,
                        SeatID = s.SeatId
                    }));
                    await _Context.SaveChangesAsync();

                    await Transaction.CommitAsync();


                    var seatDTOS = new List<SeatDTO>();
                    

                    foreach(var Seat in Seats)
                    {
                        SeatDTO seat = new SeatDTO
                        {
                            IsLocked = Seat.IsLocked,
                            SeatID = Seat.SeatId,
                            SeatNumber = Seat.SeatNumber,
                            SeatRow = Seat.SeatRow,
                            SeatType = Seat.SeatType
                        };
                        seatDTOS.Add(seat);
                    }

                    InitBookingResult.movieBooking.Seats = seatDTOS;


                    return InitBookingResult;

                }
                catch (Exception ex) 
                {
                    await Transaction.RollbackAsync();
                }

                return (null, IResult);
        }

        }

        public async Task<MovieBookingDTO> GetPrevBooking(long BookingID)
        {
            long? PrevBookingID = await _Context.MovedMovieBookings.Where(m => m.NewBookingID == BookingID)
                .Select(m => m.PrevBookingID).FirstOrDefaultAsync();
            if (PrevBookingID == null || PrevBookingID == default(long)) return null;
            else return await GetBookingByID(PrevBookingID.Value);
        }


    }
}
