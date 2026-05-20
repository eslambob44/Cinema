using CinamaDataAccessLayer.Models;
using CinemaApi.Options;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using static clsUserRefreshTokenData;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CinemaApi
{
    public class RefreshTokenService
    {

        public string GenerateRandomToken()
        {
            byte[] data = new byte[32];
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }

            var result = new StringBuilder(32);
            foreach (byte b in data)
            {
                result.Append(chars[b % chars.Length]);
            }

            return result.ToString();
        }
    }
}
