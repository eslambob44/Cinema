using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinemaApi;
using CinemaApi.Options;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CinemaBusinessLayer.Services
{
    public class CustomerJwtTokenService: ICustomerTokenService
    {
        private readonly IOptions<JWTOptions> _jwtOptions;
        private readonly CustomerRefreshTokenData _customerRefreshTokenData;

        public CustomerJwtTokenService(IOptions<JWTOptions> jwtOptions , CustomerRefreshTokenData customerRefreshTokenData)
        {
            _jwtOptions = jwtOptions;
            this._customerRefreshTokenData = customerRefreshTokenData;
        }



        public async Task<AccessTokenResponse> GenerateToken(Customer customer , IEnumerable<Claim> Additionalclaims = null)
        {
            var AccessToken = GenerateAccessToken(customer, Additionalclaims);
            if (string.IsNullOrEmpty(AccessToken))
                return null;

            var RefreshToken =await  GenerateRefreshToken(customer);
            if (string.IsNullOrEmpty(RefreshToken))
                return null;


            return new AccessTokenResponse
            {
                AccessToken = AccessToken,
                ExpiresIn = ((DateTimeOffset)DateTime.Now.AddMinutes(_jwtOptions.Value.ExpireMinutes)).ToUnixTimeMilliseconds(),
                RefreshToken = RefreshToken
            };




        }

        private string GenerateAccessToken(Customer customer, IEnumerable<Claim> Additionalclaims = null)
        {
            if (customer == null) return null;
            JWTOptions jwtOptions = _jwtOptions.Value;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>()
            {
            new Claim(ClaimTypes.NameIdentifier,customer.CustomerID.ToString()),
            new Claim(ClaimTypes.Name , customer.UserName.ToString()),
            new Claim(ClaimTypes.Email,customer.Email),
            new Claim ("DateOfBirth" , customer.BirthDate.ToString()),
            new Claim(ClaimTypes.Role,"Customer")
        };
            if(Additionalclaims!= null)
                claims.AddRange(Additionalclaims);
            

            var token = new JwtSecurityToken(
                issuer: jwtOptions.Issuer,
                audience: jwtOptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwtOptions.ExpireMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token).ToString();
        }

        private async Task<string> GenerateRefreshToken(Customer custoemr)
        {
            RefreshTokenService refreshTokenService = new RefreshTokenService();
            string Token = refreshTokenService.GenerateRandomToken();

            var Result = await _customerRefreshTokenData.AddRefreshTokenToCustomer(custoemr, Token 
                , DateOnly.FromDateTime(DateTime.Now.AddDays(_jwtOptions.Value.RefreshTokenExpirationDays)));

            if (Result.Succeeded)
                return Token;
            else return null;

        }


        public async Task<AccessTokenResponse> GenerateToken(string RefreshToken , IEnumerable<Claim> Additionalclaims = null)
        {
            if (string.IsNullOrEmpty(RefreshToken))
                return null;

            var Customer  = await _customerRefreshTokenData.GetCustomer(RefreshToken);
            if (Customer == null) return null;
            else return await GenerateToken(Customer, Additionalclaims);
        }

      

        
    }
}
