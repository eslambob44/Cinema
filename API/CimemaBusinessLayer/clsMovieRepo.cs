using CinamaDataAccessLayer.Data;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;
using static clsMovieData;

namespace CinemaBusinessLayer
{
    public class clsMovieRepo
    {
        private readonly clsMovieWithContextData _movieData;

        public clsMovieRepo(clsMovieWithContextData movieData)
        {
            this._movieData = movieData;
        }

        async public Task<MovieWithItsShowTimesDTO> GetMovie(int MovieID)
        {
            return await _movieData.GetMovie(MovieID);
        }

        async public Task<ListContainer<MovieDTO>> GetCustomerFavoriteMovies(int CustomerID , int Page = 1)
        {
            if (Page < 1) Page = 1;

            if (CustomerID < 0) return null;

            else
            {

                var Result = await _movieData.GetCustomerFavoriteMovies(CustomerID, Page);
                return new ListContainer<MovieDTO>()
                {
                    Page = Page,
                    TotalPages = Result.TotalPages,
                    TotalResults = Result.TotalResult,
                    Results = Result.Movies
                };
            }
        }

        async public Task<IdentityResult> AddMovieToCustomerFavorite(int CustomerID , long MovieID)
        {
            if (CustomerID < 0)
                return IdentityResult.Failed
                    (new IdentityError { Description = "Customer id cannot be less than 1" });
            if(MovieID < 0)
                return IdentityResult.Failed
                (new IdentityError { Description = "Movie id cannot be less than 1" });



            var Result =  await _movieData.AddMovieToFavorite(CustomerID , MovieID);
            if (Result.Succeeded) return Result;

            else
            {
                bool IsCustomerHasThisMovieInFavoriteVar =
                    await IsCustomerHasThisMovieInFavorite(CustomerID, MovieID);

                if (IsCustomerHasThisMovieInFavoriteVar)
                {
                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description =
                        "Customer already has this movie in the favorite"
                        });
                    
                }else
                {

                    return IdentityResult.Failed(
                        new IdentityError
                        {
                            Description = "Can't add this movie to favorite"
                        });
                }
            }
        }

        async public Task<IdentityResult> RemoveMovieFromCustomerFavorite (int CustomerID , long MovieID)
        {
            if (CustomerID < 0)
                return IdentityResult.Failed
                    (new IdentityError { Description = "Customer id cannot be less than 1" });
            if (MovieID < 0)
                return IdentityResult.Failed
                (new IdentityError { Description = "Movie id cannot be less than 1" });

            var Result = await _movieData.RemoveMovieFromFavorite(CustomerID, MovieID);
            if (Result.Succeeded) return IdentityResult.Success;
            else
            {
                var IsCustomerHasMovieInFavorite = await _movieData.IsCustomerAddThisMovieToFavorite(CustomerID, MovieID);
                if (!IsCustomerHasMovieInFavorite)
                    return IdentityResult.Failed(new IdentityError { Description = "Customer don't have this movie in favorite" });
                else return Result;
            }
        }

        async   public Task<bool> IsCustomerHasThisMovieInFavorite(
            int CustomerID , long MovieID)
        {
            

            return await _movieData.IsCustomerAddThisMovieToFavorite(CustomerID , MovieID);
        }

        
    }
}
