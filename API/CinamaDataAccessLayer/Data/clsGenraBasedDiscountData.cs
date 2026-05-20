
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;
using static clsDiscountData;

static public class clsGenraBasedDiscountData
{
    static public event Action<Exception> OnErrorOccur;
    public class GenraBasedDiscountDTO : DiscountDTO
    {
        public int id { get; set; }
        public short GenraID { get; set; }

        

        public GenraBasedDiscountDTO()
        {
            
        }

        public GenraBasedDiscountDTO(DiscountDTO DTO) : base(DTO)
        {
            
        }
    }
    static public (int? id, int? DiscountID) Insert(GenraBasedDiscountDTO DTO)
    {
        int? ID = null;
        int? DiscountID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewGenraBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    SqlParameter outPutParam = new SqlParameter("@DiscountID", SqlDbType.Int);
                    outPutParam.Direction = ParameterDirection.Output;
                    Command.Parameters.Add(outPutParam);
                    Command.Parameters.AddWithValue("@GenraID", DTO.GenraID);
                    Command.Parameters.AddWithValue("@From", DTO.From);
                    Command.Parameters.AddWithValue("@To", DTO.To);
                    Command.Parameters.AddWithValue("@DiscountPercentage", (float)DTO.DiscountPercentage);
                    if (string.IsNullOrEmpty(DTO.Description))
                        Command.Parameters.AddWithValue("@Description", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Description", DTO.Description);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int Temp))
                    {
                        ID = Temp;
                        DiscountID = Convert.ToInt32(outPutParam.Value);
                    }

                }
            }
        }
        catch (Exception ex)
        {
            OnErrorOccur?.Invoke(ex);
        }
        return (ID, DiscountID);
    }
    static public bool Update(GenraBasedDiscountDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateGenraBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@From", DTO.From);
                    Command.Parameters.AddWithValue("@To", DTO.To);
                    Command.Parameters.AddWithValue("@DiscountPercentage", DTO.DiscountPercentage);
                    if (string.IsNullOrEmpty(DTO.Description))
                        Command.Parameters.AddWithValue("@Description", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Description", DTO.Description);
                    Command.Parameters.AddWithValue("@id", DTO.id);
                    Command.Parameters.AddWithValue("@GenraID", DTO.GenraID); Connection.Open();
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
    static public bool Delete(int id)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteGenraBasedDiscountByid", Connection))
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
    static public bool DeleteByDiscountID(int DiscountID)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteGenraBasedDiscountByDiscountID", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"DiscountID", DiscountID);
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

    static public GenraBasedDiscountDTO Find(int id)
    {
        GenraBasedDiscountDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindGenraBasedDiscountByid", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", id);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new GenraBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
                            DTO.DiscountType = 2;
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            if (Reader["Description"] == DBNull.Value)
                                DTO.Description = null;
                            else
                                DTO.Description = (string)Reader["Description"];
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


    static public GenraBasedDiscountDTO FindByDiscountID(int DiscountID)
    {
        GenraBasedDiscountDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindGenraBasedDiscountByDiscountID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DiscountID", DiscountID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new GenraBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
                            DTO.DiscountType = 2;
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            if (Reader["Description"] == DBNull.Value)
                                DTO.Description = null;
                            else
                                DTO.Description = (string)Reader["Description"];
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
    static public List<GenraBasedDiscountDTO> List()
    {
        List<GenraBasedDiscountDTO> liDTO = new List<GenraBasedDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListGenraBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            GenraBasedDiscountDTO DTO = new GenraBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.GenraID = (short)Reader["GenraID"]; liDTO.Add(DTO);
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
    async static public Task<List<GenraBasedDiscountDTO>> ListAsync()
    {
        List<GenraBasedDiscountDTO> liDTO = new List<GenraBasedDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListGenraBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            GenraBasedDiscountDTO DTO = new GenraBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.GenraID = (short)Reader["GenraID"]; liDTO.Add(DTO);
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

