using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class CustomerFavoriteMovie
    {
        public int Id { get; set; }
        public int CustomerID { get; set; }
        public long MovieID { get; set; }

        public Customer Customer { get; set; }
        public Movie Movie { get; set; }
    }
}
