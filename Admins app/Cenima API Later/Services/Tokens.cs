using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Utility;

namespace Cenima_API_Later.Services
{
    public class Tokens: Utility.ITokenService
    {
        public string jwtToken { get; set; }    

        public string refreshToken { get; set; }


        static private string FolderPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Cinema");
        static private string FilePath { get; } = Path.Combine(FolderPath, "Tokens.json");

         public void SaveTokens(string JwtToken , string RefreshToken)
        {
            string JsonTokens = JsonConvert.SerializeObject(new { jwtToken = JwtToken , refreshToken = RefreshToken});
             SaveTokens(JsonTokens);
        }



        public void SaveTokens(Tokens Tokens)
        {
            SaveTokens(Tokens.jwtToken, Tokens.refreshToken);   
        }


        static private bool CheckTokens(string JsonTokens)
        {
            Tokens tokens = new Tokens();

            tokens = JsonConvert.DeserializeObject<Tokens>(JsonTokens);

            return tokens != null;
        }
        static public bool SaveTokens(string JsonTokens)
        {
            if(!CheckTokens(JsonTokens)) return false;

            if(!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
            }
             File.WriteAllText(FilePath, JsonTokens);

            return true;
        }

         public Tokens GetTokens()
        {
            if (!Directory.Exists(FolderPath)) return null;

            else if (!File.Exists(FilePath)) return null;
            else return JsonConvert.DeserializeObject<Tokens>(File.ReadAllText(FilePath));
        }

        static public void DeleteTokens()
        {
            if (!Directory.Exists(FolderPath)) return;

            else
            {
                File.Delete(FilePath);
            }
        }

        ITokenService ITokenService.GetTokens()
        {
            return this.GetTokens();
        }

        public void SaveTokens(ITokenService tokenService)
        {
            SaveTokens(tokenService.jwtToken, tokenService.refreshToken);
        }
    }
}
