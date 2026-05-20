using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Data
{
    public class CustomerDTO
    {

       public int CustomerID { get; set; }
        public string UserName { get; set; }
        public string Email {  get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
