
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsMovieShowTimeData
{
    static public event Action<Exception> OnErrorOccur;
    public class MovieShowTimeDTO
    {
        public long id { get; set; }
        public long MovieID { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public double TicketPrice { get; set; }
    }
    static public long? Insert(MovieShowTimeDTO DTO)
    {
        long? ID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewMovieShowTime", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MovieID", DTO.MovieID);
                    Command.Parameters.AddWithValue("@Start", DTO.Start);
                    Command.Parameters.AddWithValue("@End", DTO.End);
                    Command.Parameters.AddWithValue("@TicketPrice", DTO.TicketPrice);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && long.TryParse(Result.ToString(), out long Temp))
                    {
                        ID = Temp;
                    }

                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return ID;
    }
    static public bool Update(MovieShowTimeDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateMovieShowTime", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", DTO.id);
                    Command.Parameters.AddWithValue("@Start", DTO.Start);
                    Command.Parameters.AddWithValue("@End", DTO.End);
                    Command.Parameters.AddWithValue("@TicketPrice", DTO.TicketPrice); Connection.Open();
                    IsUpdated = Command.ExecuteNonQuery() > 0;

                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }

        return IsUpdated;

    }
    static public bool Delete(long id)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteMovieShowTimeByid", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"id", id);
                    Connection.Open();
                    IsDeleted = Command.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (Exception e)
        {
            OnErrorOccur?.Invoke(e);
        }
        return IsDeleted;
    }

    static public MovieShowTimeDTO Find(long id)
    {
        MovieShowTimeDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindMovieShowTimeByid", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", id);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"];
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
    static public List<(MovieShowTimeDTO ShowTime , string MovieName)> List()
    {
        List<(MovieShowTimeDTO ShowTime, string MovieName)> liDTO 
            = new List<(MovieShowTimeDTO ShowTime, string MovieName)>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListShowTimes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"];

                            string MovieName = (string)Reader["Name"];
                            
                            liDTO.Add((DTO,MovieName));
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
    async static public Task<List<(MovieShowTimeDTO ShowTime, string MovieName)>> ListAsync()
    {
        List<(MovieShowTimeDTO ShowTime, string MovieName)> liDTO =
            new List<(MovieShowTimeDTO ShowTime, string MovieName)>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListShowTimes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"];
                            string MovieName = (string)Reader["Name"];
                            liDTO.Add((DTO, MovieName));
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

    static public List<MovieShowTimeDTO> ListActiveMovieShowTimes(long MovieID)
    {
        List<MovieShowTimeDTO> liDTO = new List<MovieShowTimeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetMovieActiveShowTimes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MovieID", MovieID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"]; liDTO.Add(DTO);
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

    async static public Task<List<MovieShowTimeDTO>> ListActiveMovieShowTimesAsync(long MovieID)
    {
        List<MovieShowTimeDTO> liDTO = new List<MovieShowTimeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetMovieActiveShowTimes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MovieID", MovieID);
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"]; liDTO.Add(DTO);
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

     static public List<MovieShowTimeDTO> GetShowTimesInDay(DateTime Day)
    {
        List<MovieShowTimeDTO> liDTO = new List<MovieShowTimeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetShowTimesInDay", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Day", Day);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"]; liDTO.Add(DTO);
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

    static public List<MovieShowTimeDTO> GetTimesOverlappingWithStartAndEndTimes(DateTime start, DateTime end)
    {
        List<MovieShowTimeDTO> liDTO = new List<MovieShowTimeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetTimesOverlappingWithStartAndEndTimes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Start", start);
                    Command.Parameters.AddWithValue("@End", end);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            MovieShowTimeDTO DTO = new MovieShowTimeDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.MovieID = (long)Reader["MovieID"];
                            DTO.Start = (DateTime)Reader["Start"];
                            DTO.End = (DateTime)Reader["End"];
                            DTO.TicketPrice = (double)Reader["TicketPrice"]; liDTO.Add(DTO);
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



}

