
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;
static public class clsSeatData
{
    static public event Action<Exception> OnErrorOccur;
    public class SeatDTO
    {
        public short SeatID { get; set; }
        public string SeatRow { get; set; }
        public byte SeatType { get; set; }
        public byte IsLocked { get; set; }
        public byte SeatNumber { get; set; }

    }

    public class UrgentLockBookingsDTO
    {
        public long ID { get; set; }
        public string Email {  get; set; }
        public string MovieName { get; set; }
        public DateTime Start { get; set; }
    }
    static public bool UpdateSeatType(short SeatID , byte SeatType)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateSeatTypeForSeat", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatID", SeatID);
              
                    Command.Parameters.AddWithValue("@SeatType", SeatType);
                    Connection.Open();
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

    static public bool UpdateSeatAvailability(short SeatID, byte IsLocked)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateSeatAvailability", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatID", SeatID);

                    Command.Parameters.AddWithValue("@IsLocked", IsLocked);
                    Connection.Open();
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

    static public SeatDTO Find(short SeatID)
    {
        SeatDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindSeatBySeatID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatID", SeatID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new SeatDTO();

                            DTO.SeatID = (short)Reader["SeatID"];
                            DTO.SeatRow = (string)Reader["SeatRow"];
                            DTO.SeatType = (byte)Reader["SeatType"];
                            DTO.IsLocked = (byte)Reader["IsLocked"];
                            DTO.SeatNumber = (byte)Reader["SeatNumber"];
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
    static public SeatDTO Find(string SeatRow, byte SeatNumber)
    {
        SeatDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindSeatBySeatRowAndSeatNumber", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatRow", SeatRow);
                    Command.Parameters.AddWithValue("@SeatNumber", SeatNumber);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new SeatDTO();

                            DTO.SeatID = (short)Reader["SeatID"];
                            DTO.SeatRow = (string)Reader["SeatRow"];
                            DTO.SeatType = (byte)Reader["SeatType"];
                            DTO.IsLocked = (byte)Reader["IsLocked"];
                            DTO.SeatNumber = (byte)Reader["SeatNumber"];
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
    static public List<SeatDTO> List()
    {
        List<SeatDTO> liDTO = new List<SeatDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListSeats", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            SeatDTO DTO = new SeatDTO();

                            DTO.SeatID = (short)Reader["SeatID"];
                            DTO.SeatRow = (string)Reader["SeatRow"];
                            DTO.SeatType = (byte)Reader["SeatType"];
                            DTO.IsLocked = (byte)Reader["IsLocked"];
                            DTO.SeatNumber = (byte)Reader["SeatNumber"]; liDTO.Add(DTO);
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
    async static public Task<List<SeatDTO>> ListAsync()
    {
        List<SeatDTO> liDTO = new List<SeatDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListSeats", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            SeatDTO DTO = new SeatDTO();

                            DTO.SeatID = (short)Reader["SeatID"];
                            DTO.SeatRow = (string)Reader["SeatRow"];
                            DTO.SeatType = (byte)Reader["SeatType"];
                            DTO.IsLocked = (byte)Reader["IsLocked"];
                            DTO.SeatNumber = (byte)Reader["SeatNumber"]; liDTO.Add(DTO);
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

    async static public Task<List<UrgentLockBookingsDTO>> UrgentLock (short SeatID , 
        DateTime DateFrom , DateTime DateTo)
    {
        List<UrgentLockBookingsDTO> liDTO = new List<UrgentLockBookingsDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_SeatUrgengLock", Connection))
                {
                    Command.Parameters.AddWithValue("@SeatID", SeatID);
                    Command.Parameters.AddWithValue("@DateFrom", DateFrom);
                    Command.Parameters.AddWithValue("@DateTo",DateTo);
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            UrgentLockBookingsDTO dto = new UrgentLockBookingsDTO();
                            dto.Email = (string)Reader["Email"];
                            dto.ID = (long)Reader["ID"];
                            dto.MovieName = (string)Reader["MovieName"];
                            dto.Start = (DateTime)Reader["Start"];
                            liDTO.Add(dto);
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

