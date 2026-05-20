
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;
using static clsDiscountData;

static public class clsShowTimeBasedDiscountData
{
    static public event Action<Exception> OnErrorOccur;
    public class ShowTimeBasedDiscountDTO : DiscountDTO
    {
        public int id { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }

        public ShowTimeBasedDiscountDTO()
        {
            
        }

        public ShowTimeBasedDiscountDTO(DiscountDTO DTO):base(DTO)
        {
            
        }
    }
    static public (int? id, int? DiscountID) Insert(ShowTimeBasedDiscountDTO DTO)
    {
        int? ID = null;
        int? DiscountID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewShowTimeBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.CommandType = CommandType.StoredProcedure;

                    SqlParameter outPutParam = new SqlParameter("@DiscountID", SqlDbType.Int);
                    outPutParam.Direction = ParameterDirection.Output;
                    Command.Parameters.Add(outPutParam);
                    Command.Parameters.AddWithValue("@From", DTO.From);
                    
                    Command.Parameters.AddWithValue("@To", DTO.To);
                    Command.Parameters.AddWithValue("@DiscountPercentage", (float)DTO.DiscountPercentage);
                    if (string.IsNullOrEmpty(DTO.Description))
                        Command.Parameters.AddWithValue("@Description", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Description", DTO.Description);
                    Command.Parameters.AddWithValue("@TimeFrom", DTO.TimeFrom.ToTimeSpan());
                    Command.Parameters.AddWithValue("@TimeTo", DTO.TimeTo.ToTimeSpan());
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
    static public bool Update(ShowTimeBasedDiscountDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateShowTimeBasedDiscount", Connection))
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
                    Command.Parameters.AddWithValue("@TimeFrom", DTO.TimeFrom.ToTimeSpan());
                    Command.Parameters.AddWithValue("@TimeTo", DTO.TimeTo.ToTimeSpan()); Connection.Open();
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
                using (SqlCommand Command = new SqlCommand("SP_DeleteShowTimeBasedDiscountByid", Connection))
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
                using (SqlCommand Command = new SqlCommand("SP_DeleteShowTimeBasedDiscountByDiscountID", Connection))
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

    static public ShowTimeBasedDiscountDTO Find(int id)
    {
        ShowTimeBasedDiscountDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindShowTimeBasedDiscountByid", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@id", id);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new ShowTimeBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.TimeFrom = TimeOnly.Parse(Reader["TimeFrom"].ToString());
                            DTO.TimeTo = TimeOnly.Parse(Reader["TimeTo"].ToString());
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.DiscountType = (short)Reader["DiscountType"];
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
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

    static public ShowTimeBasedDiscountDTO FindByDiscountID (int DiscountID)
    {
        ShowTimeBasedDiscountDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindShowTimeBasedDiscountByDiscountID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DiscountID", DiscountID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new ShowTimeBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.TimeFrom =TimeOnly.Parse(Reader["TimeFrom"].ToString());
                            DTO.TimeTo = TimeOnly.Parse(Reader["TimeTo"].ToString());
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.DiscountType = (short)Reader["DiscountType"];
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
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
    static public List<ShowTimeBasedDiscountDTO> List()
    {
        List<ShowTimeBasedDiscountDTO> liDTO = new List<ShowTimeBasedDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListShowTimeBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            ShowTimeBasedDiscountDTO DTO = new ShowTimeBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.TimeFrom = (TimeOnly)Reader["TimeFrom"];
                            DTO.TimeTo = (TimeOnly)Reader["TimeTo"]; liDTO.Add(DTO);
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
    async static public Task<List<ShowTimeBasedDiscountDTO>> ListAsync()
    {
        List<ShowTimeBasedDiscountDTO> liDTO = new List<ShowTimeBasedDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListShowTimeBasedDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            ShowTimeBasedDiscountDTO DTO = new ShowTimeBasedDiscountDTO();

                            DTO.id = (int)Reader["id"];
                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.TimeFrom = (TimeOnly)Reader["TimeFrom"];
                            DTO.TimeTo = (TimeOnly)Reader["TimeTo"]; liDTO.Add(DTO);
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

