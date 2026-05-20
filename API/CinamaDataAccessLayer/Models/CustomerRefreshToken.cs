using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class CustomerRefreshToken
    {
        public int Id { get; set; }

        public int CustomerID { get; set; }

        public long TokenId { get; set; }

        public virtual RefreshToken Token { get; set; }

        public virtual Customer Customer { get; set; }
    }
}
