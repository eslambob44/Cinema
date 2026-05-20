using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static clsMovieData;
using static clsMovieShowTimeData;

namespace CinamaDataAccessLayer.Data
{

    public class MovieWithItsShowTimesDTO
    {
        public MovieDTO Movie { get; set; }
        public List<MovieShowTimeDTO> ShowTimes {  get; set; }
    }
    public class clsMovieWithContextData
    {
        private readonly ApplicationDbContext _context;

        public clsMovieWithContextData(ApplicationDbContext context)
        {
            this._context = context;
        }



        async public Task<MovieWithItsShowTimesDTO> GetMovie(int MovieID)
        {

            Movie? Result = null;
            try
            {
                 Result = await _context.Movies.AsNoTracking()
                    .Include(m => m.ShowTimes.Where(s=>s.Start>=DateTime.Now)).Include(m => m.MovieGenras).ThenInclude(g => g.Genra).AsSplitQuery()
                    .Where(m => m.MovieId == MovieID )
                    .FirstOrDefaultAsync();

            }
            catch(Exception ex)
            {

            }
            if (Result == null) return null;
            else
            {
                return new MovieWithItsShowTimesDTO
                {
                    Movie = new MovieDTO
                    {
                        AgeRating = Result.AgeRating,
                        Description = Result.Description,
                        DurationMinutes = Result.DurationMinutes,
                        Genras = Result.MovieGenras.Select(g => g.Genra.GenraName).ToArray(),
                        MovieID = Result.MovieId,
                        Name = Result.Name,
                        PosterPath = Result.PosterPath,
                        Rating = Result.Rating,
                        ReleaseDate = Result.ReleaseDate.ToDateTime(TimeOnly.MinValue)
                    },
                    ShowTimes = Result.ShowTimes.Select(s => new MovieShowTimeDTO
                    {
                        id = s.Id,
                        MovieID = s.MovieId,
                        End = s.End,
                        Start = s.Start,
                        TicketPrice = s.TicketPrice
                    }).ToList()
                };
            }
        }

        async public Task<(int TotalResult , int TotalPages , List<MovieDTO> Movies)> GetCustomerFavoriteMovies
            (int CustomerID  , int Page = 1)
        {
            if (Page < 1) Page = 1;
            List<MovieDTO> Result = await _context.Customers.AsNoTracking().Where(f=>f.CustomerID==CustomerID)
                .SelectMany(c => c.FavoriteMovies).Select(m=>new MovieDTO
                {
                    AgeRating = m.AgeRating,
                    Description= m.Description,
                    DurationMinutes = m.DurationMinutes,
                    Genras = m.MovieGenras.Select(g=>g.Genra.GenraName).ToArray(),
                    MovieID= m.MovieId,
                    Name = m.Name,
                    PosterPath = m.PosterPath,
                    Rating= m.Rating,
                    ReleaseDate = m.ReleaseDate.ToDateTime(TimeOnly.MinValue)   
                }).Skip((Page-1)*10).Take(10).ToListAsync();
            int TotalResult = await _context.Customers.AsNoTracking().Where(f => f.CustomerID == CustomerID)
                .SelectMany(c => c.FavoriteMovies).CountAsync();

            int TotalPages = (int)Math.Ceiling(TotalResult / 10f);
            return (TotalResult, TotalPages, Result);
        }

         

        async public Task<IdentityResult> AddMovieToFavorite(int CustomerID , long MovieID)
        {
            var FavoriteMovie = new CustomerFavoriteMovie
            {
                CustomerID = CustomerID,
                MovieID = MovieID
            };

            _context.CustomerFavoriteMovies.Add(FavoriteMovie);
            try
            {
                int Result = await _context.SaveChangesAsync();
                if(Result >0) return IdentityResult.Success;

            }
            catch (Exception ex)
            {

            }

            return IdentityResult.Failed
                (new IdentityError { Description = "Can't add this movie to favorite" });
        }


        async public Task<IdentityResult> RemoveMovieFromFavorite(int CustomerID , long MovieID)
        {
            try
            {
                var Result = await _context.CustomerFavoriteMovies.Where(f => f.CustomerID == CustomerID && f.MovieID == MovieID)
                    .ExecuteDeleteAsync();
                if (Result > 0) return IdentityResult.Success;
                else
                    return IdentityResult.Failed(new IdentityError { Description = "Can't delete movie from favorite" });
            }
            catch(DbUpdateException ex)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Can't delete movie from favorite" });
            }
        }

        async public Task<bool> IsCustomerAddThisMovieToFavorite(int CustomerID, long MovieID)
        {
            bool IsFavorite = await _context.CustomerFavoriteMovies
                .AnyAsync(f=>f.CustomerID == CustomerID&& f.MovieID==MovieID);

            return IsFavorite;
        }

    }
}
