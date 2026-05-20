using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string HashedPassword { get; set; }
        public string Email {  get; set; }  
        public string NormalizedEmail { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateOnly BirthDate { get; set; }

        public ICollection<Movie> FavoriteMovies { get; set; }
    }
}
