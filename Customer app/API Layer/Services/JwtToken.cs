using Newtonsoft.Json;
using System;
using System.IO;

using Utility;

namespace API_Layer.Services
{
    internal class JwtToken : Utility.ITokenService
    {

        public string TokenType { get; set; }

        public  string AccessToken { get; set; }
        [JsonProperty("refreshToken")]
        public  string RefreshToken { get; set; }
        public  long ExpiresIn { get; set; }

        [NonSerialized]
        public DateTime AccessTokenExpirationDate;


        static private string FolderPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinemaCustomer");
        static private string FilePath { get; } = Path.Combine(FolderPath, "Tokens.json");

        [JsonIgnore]
        public string jwtToken { get => AccessToken; set => AccessToken = value; }

        [JsonIgnore]
        public string refreshToken { get => RefreshToken; set => RefreshToken=value; }

        public JwtToken() { }
        private JwtToken(string AccessToken , string RefreshToken , DateTime ExpirationDate)
        {
            this.AccessToken = AccessToken;
            this.RefreshToken = RefreshToken;
            this.AccessTokenExpirationDate = ExpirationDate;
        }
        public JwtToken GetTokens()
        {



            if(!Directory.Exists(FolderPath)) return null;
            
            if(!File.Exists(FilePath)) return null;

            string TokenContent = File.ReadAllText(FilePath);

            JwtToken Token = JsonConvert.DeserializeObject<JwtToken>(TokenContent);

            DateTime ExpirationDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            ExpirationDate = ExpirationDate.AddMilliseconds(Token.ExpiresIn).ToLocalTime();



            return new JwtToken(Token.AccessToken, Token.RefreshToken, ExpirationDate);


        }
        public void SaveTokens(JwtToken Token)
        {
            string DocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (!Directory.Exists(FolderPath)) Directory.CreateDirectory(FolderPath);
            
            string Content = JsonConvert.SerializeObject(Token);

            File.WriteAllText(FilePath, Content);
        }

        ITokenService ITokenService.GetTokens()
        {
            return this.GetTokens();
        }

        public void SaveTokens(ITokenService tokenService)
        {
            SaveTokens((JwtToken)tokenService);
        }

        internal void Clear()
        {
            File.Delete(FilePath);
        }
    }
}
