using CinamaDataAccessLayer.Data;
using CinemaApi.Options;
using CinemaBusinessLayer.Services;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static clsUserRefreshTokenData;

namespace CinemaApi
{

    public class UserJwtTokenService : IUserTokenService
    {
        private readonly RefreshTokenService _refreshTokenService;

        public IOptions<JWTOptions> _JwtOptions { get; }

        public UserJwtTokenService(IOptions<JWTOptions> _jwtOptions, RefreshTokenService refreshTokenService)
        {
            _JwtOptions = _jwtOptions;
            this._refreshTokenService = refreshTokenService;
        }



        public Task<AccessTokenResponse> GenerateToken(clsUser user, IEnumerable<Claim> AdditionalClaims = null)
        {
            if (user == null) return null;

            if (AdditionalClaims == null)
                AdditionalClaims = new List<Claim>();

            AdditionalClaims=AdditionalClaims.Append(new Claim("IsActive", user.IsActive.ToString()));


            string JwtToken = GenerateJwtToken(user.UserID, user.UserName,user.Email, new string[] { user.Role.Role }, AdditionalClaims);
            if (JwtToken == null) return null;

            string RefreshToken = GenerateRefreshToken(user);
            if (RefreshToken == null) return null;

            else return Task.FromResult(new AccessTokenResponse
            {
                AccessToken = JwtToken,
                ExpiresIn = ((DateTimeOffset)DateTime.Now.AddMinutes(_JwtOptions.Value.ExpireMinutes)).ToUnixTimeMilliseconds(),
                RefreshToken = RefreshToken
            });

        }

        private string GenerateJwtToken(int ID, string Name,string Email ,string[] Roles, IEnumerable<Claim> AdditionalClaims = null)
        {
            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Name ,Name),
            new Claim(JwtRegisteredClaimNames.NameId , ID.ToString(), "int"),
            new Claim(JwtRegisteredClaimNames.Iat , new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(),ClaimValueTypes.Date),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim (JwtRegisteredClaimNames.Email,Email)
        };

            // Add roles to the token
            foreach (var Role in Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, Role));
            }

            // Add custom claims
            if (AdditionalClaims != null)
            {
                foreach (var claim in AdditionalClaims)
                {
                    claims.Add(claim);
                }
            }


            var NotBefore = DateTime.UtcNow;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_JwtOptions.Value.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddMinutes(Convert.ToDouble(_JwtOptions.Value.ExpireMinutes));

            var token = new JwtSecurityToken(
                issuer: _JwtOptions.Value.Issuer,
                audience: _JwtOptions.Value.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds,
                notBefore: NotBefore
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string GenerateRefreshToken(clsUser User)
        {
            if (User == null) return null;

            UserRefreshTokenDTO DTO = new UserRefreshTokenDTO();

            DTO.Token = _refreshTokenService.GenerateRandomToken();
            DTO.IsActive = true;
            DTO.ExpirationDate = DateTime.Now.AddDays(_JwtOptions.Value.RefreshTokenExpirationDays);
            DTO.UserID = User.UserID;

            clsUserRefreshToken RefreshToken = new clsUserRefreshToken();
            RefreshToken.CopyFromDTO(DTO);
            if (RefreshToken.Save())
                return DTO.Token;
            else return null;
        }


        public Task<AccessTokenResponse> GenerateToken(string RefreshToken, IEnumerable<Claim> Additionalclaims = null)
        {
            clsUserRefreshToken userRefreshToken = clsUserRefreshToken.Find(RefreshToken);
            if (userRefreshToken == null) return null;
            
            clsUser User = clsUser.Find(userRefreshToken.UserID);
            if (User == null) return null;
            else return GenerateToken(User, Additionalclaims);
        }
    }
}
