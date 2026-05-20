using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Authentication.BearerToken;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBusinessLayer.Services
{
    public interface ITokenService<TUser>
    {

        public Task<AccessTokenResponse> GenerateToken(TUser user, IEnumerable<Claim> AdditionalClaims = null);

        public Task<AccessTokenResponse> GenerateToken(string RefreshToken, IEnumerable<Claim> Additionalclaims = null);
    }


    public interface ICustomerTokenService : ITokenService<Customer> { }

    public interface IUserTokenService : ITokenService<clsUser> { }

}
