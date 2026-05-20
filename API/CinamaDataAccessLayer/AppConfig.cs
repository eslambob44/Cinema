using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer
{
    public static class AppConfig
    {
        public static IConfiguration Configuration { get; private set; } = default!;

        public static void Init(IConfiguration configuration)
        {
            Configuration = configuration;
        }
    }
}
