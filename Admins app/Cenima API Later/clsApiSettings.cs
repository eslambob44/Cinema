using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CenimaApiLayer
{
    static public class clsApiSettings
    {
        static public string Route = @"https://localhost:7158/api";

    }

    public class ListContainer<T>
    {
        public int Page {  get; set; }
        public List<T> Results { get; set; }
        public int TotalPages { get; set; }
        public int TotalResults { get; set; }
    }
}
