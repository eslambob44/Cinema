
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsSeatTypeData
{
    static public event Action<Exception> OnErrorOccur;
    public class SeatTypeDTO
    {
        public byte id { get; set; }
        public string SeatType { get; set; }
        public byte AdditionalCost { get; set; }
    }
    static public byte? Insert(SeatTypeDTO DTO)
    {
        byte? ID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewSeatType", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatType", DTO.SeatType);
                    Command.Parameters.AddWithValue("@AdditionalCost", DTO.AdditionalCost);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && byte.TryParse(Result.ToString(), out byte Temp))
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
    static public bool Update(SeatTypeDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateSeatType", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", DTO.id);
                    Command.Parameters.AddWithValue("@AdditionalCost", DTO.AdditionalCost); Connection.Open();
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
    static public bool Delete(byte id)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteSeatTypeByid", Connection))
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
    static public bool Delete(string SeatType)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteSeatTypeBySeatType", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"SeatType", SeatType);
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

    static public SeatTypeDTO Find(byte id)
    {
        SeatTypeDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindSeatTypeByid", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", id);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new SeatTypeDTO();

                            DTO.id = (byte)Reader["id"];
                            DTO.SeatType = (string)Reader["SeatType"];
                            DTO.AdditionalCost = (byte)Reader["AdditionalCost"];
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
    static public SeatTypeDTO Find(string SeatType)
    {
        SeatTypeDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindSeatTypeBySeatType", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatType", SeatType);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new SeatTypeDTO();

                            DTO.id = (byte)Reader["id"];
                            DTO.SeatType = (string)Reader["SeatType"];
                            DTO.AdditionalCost = (byte)Reader["AdditionalCost"];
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
    static public List<SeatTypeDTO> List()
    {
        List<SeatTypeDTO> liDTO = new List<SeatTypeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListSeatTypes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            SeatTypeDTO DTO = new SeatTypeDTO();

                            DTO.id = (byte)Reader["id"];
                            DTO.SeatType = (string)Reader["SeatType"];
                            DTO.AdditionalCost = (byte)Reader["AdditionalCost"]; liDTO.Add(DTO);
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
    async static public Task<List<SeatTypeDTO>> ListAsync()
    {
        List<SeatTypeDTO> liDTO = new List<SeatTypeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListSeatTypes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            SeatTypeDTO DTO = new SeatTypeDTO();

                            DTO.id = (byte)Reader["id"];
                            DTO.SeatType = (string)Reader["SeatType"];
                            DTO.AdditionalCost = (byte)Reader["AdditionalCost"]; liDTO.Add(DTO);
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

    static public bool IsSeatTypeUsedBefore(string SeatType)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsSeatTypeUsedBeforeInSeatTypes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SeatType", SeatType);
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

