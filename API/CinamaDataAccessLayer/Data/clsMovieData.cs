
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

static public class clsMovieData
{
    static public event Action<Exception> OnErrorOccur;
    public class MovieDTO
    {
        public long MovieID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public int? AgeRating { get; set; }
        public string PosterPath { get; set; }
        public short DurationMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string[] Genras { get; set; }
    }


    static public bool Insert(MovieDTO DTO)
    {
        bool IsInserted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewMovie", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MovieID", DTO.MovieID);
                    Command.Parameters.AddWithValue("@Name", DTO.Name);
                    Command.Parameters.AddWithValue("@Description", DTO.Description);
                    Command.Parameters.AddWithValue("@Rating", DTO.Rating);
                    if (DTO.AgeRating.HasValue)
                        Command.Parameters.AddWithValue("@AgeRating", DTO.AgeRating);
                    else
                        Command.Parameters.AddWithValue("@AgeRating", DBNull.Value);
                    Command.Parameters.AddWithValue("@PosterPath", DTO.PosterPath);
                    Command.Parameters.AddWithValue("@DurationMinutes", DTO.DurationMinutes);
                    Command.Parameters.AddWithValue("@ReleaseDate", DTO.ReleaseDate);
                    Command.Parameters.AddWithValue("@Genras", string.Join(",", DTO.Genras));
                    Connection.Open();
                   object result = Command.ExecuteScalar();
                    if(result!= null && int.TryParse(result.ToString() , out int Temp))
                    {
                        IsInserted = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return IsInserted;
    }

    static public MovieDTO Find(long MovieID)
    {
        MovieDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindMovieByMovieID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MovieID", MovieID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"];
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return DTO;
    }
    static public MovieDTO Find(string Name)
    {
        MovieDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindMovieByName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"];
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return DTO;
    }




    static public List<MovieDTO> List(string MovieName, int Page)
    {
        List<MovieDTO> liDTO = new List<MovieDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Page", Page);
                    Command.Parameters.AddWithValue("@MovieName", MovieName);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieDTO DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"]; liDTO.Add(DTO);
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return liDTO;
    }
    async static public Task<List<MovieDTO>> ListAsync(string MovieName, int Page)
    {
        List<MovieDTO> liDTO = new List<MovieDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Page", Page);
                    Command.Parameters.AddWithValue("@MovieName", MovieName);
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            MovieDTO DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"]; liDTO.Add(DTO);
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return liDTO;
    }


    static public List<MovieDTO> ListNowPlayingMovies(int Page)
    {
        List<MovieDTO> liDTO = new List<MovieDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetCurrentPlayingMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Page", Page);

                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieDTO DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"]; liDTO.Add(DTO);
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return liDTO;
    }

    static public async Task<List<MovieDTO>> ListNowPlayingMoviesAsync(int Page , string MovieName = null , string Genra = null)
    {
        List<MovieDTO> liDTO = new List<MovieDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetCurrentPlayingMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Page", Page);
                    Command.Parameters.AddWithValue("@Genra", Genra);
                    Command.Parameters.AddWithValue("@MovieName", MovieName);

                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            MovieDTO DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            if (Reader["AgeRating"] == DBNull.Value)
                                DTO.AgeRating = null;
                            else
                                DTO.AgeRating = (int?)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"]; liDTO.Add(DTO);
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return liDTO;
    }
    async static public Task<List<MovieDTO>> ListAsync(int Page)
    {
        List<MovieDTO> liDTO = new List<MovieDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetCurrentPlayingMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Page", Page);
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            MovieDTO DTO = new MovieDTO();

                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Name = (string)Reader["Name"];
                            DTO.Description = (string)Reader["Description"];
                            DTO.Rating = (double)Reader["Rating"];
                            DTO.AgeRating = (int)Reader["AgeRating"];
                            DTO.PosterPath = (string)Reader["PosterPath"];
                            DTO.DurationMinutes = (short)Reader["DurationMinutes"];
                            DTO.ReleaseDate = (DateTime)Reader["ReleaseDate"]; liDTO.Add(DTO);
                            string[] Genras = ((string)Reader["Genras"]).Split(',');
                            DTO.Genras = Genras;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return liDTO;
    }
    static public bool IsNameUsedBefore(string Name)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsNameUsedBeforeInMovies", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                    ReturnParam.Direction = ParameterDirection.ReturnValue;
                    Command.Parameters.Add(ReturnParam);
                    Connection.Open();
                    Command.ExecuteNonQuery();
                    IsUsed = Convert.ToInt32(ReturnParam.Value) > 0;
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return IsUsed;
    }

    static public (int Pages, int NumberOfResult)? GetNumberOfPagesAndResultFromListCurrentPlayingMovies(
        string MovieName = null , string Genra = null)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetNumberOfPagesAndResultWhenSearchCurrentPlayingMovie", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MovieName", MovieName);
                    Command.Parameters.AddWithValue("@Genra", Genra);
                    Connection.Open();
                    using (SqlDataReader reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int NumberOfResult = (int)reader["NumberOfResult"];
                            int Pages = (int)reader["Pages"];
                            return (Pages, NumberOfResult);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return null;
    }


    static public (int Pages, int NumberOfResult)? GetNumberOfPagesAndResultFromList(string MovieName)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetNumberOfPagesAndResultWhenSearchMovie", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MovieName", MovieName);


                    Connection.Open();
                    using (SqlDataReader reader = Command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int NumberOfResult = (int)reader["NumberOfResult"];
                            int Pages = (int)reader["Pages"];
                            return (Pages, NumberOfResult);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return null;
    }

    static public bool IsMovieExists(long MovieID)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsMovieExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MovieID", MovieID);
                    SqlParameter ReturnParam = new SqlParameter("@OutPut", SqlDbType.Int);
                    ReturnParam.Direction = ParameterDirection.ReturnValue;
                    Command.Parameters.Add(ReturnParam);
                    Connection.Open();
                    Command.ExecuteNonQuery();
                    IsUsed = Convert.ToInt32(ReturnParam.Value) > 0;
                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return IsUsed;
    }

}

