using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer
{
    static public class clsDataAccessSettings

    {
        private static string? _connectionString;

        public static string ConnectionString =>
            _connectionString ??= AppConfig.Configuration.GetConnectionString("DefaultConnectionString");


       
    }
}
