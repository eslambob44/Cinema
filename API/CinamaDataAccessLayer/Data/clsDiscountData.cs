
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsDiscountData
{
    static public event Action<Exception> OnErrorOccur;
    public class DiscountDTO
    {
        public int DiscountID { get; set; }
        public short DiscountType { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public double DiscountPercentage { get; set; }

        public string Description { get; set; }

        public DiscountDTO()
        {
            
        }

        public DiscountDTO(DiscountDTO DTO)
        {
            this.DiscountID = DTO.DiscountID;
            this.DiscountType = DTO.DiscountType;
            this.From = DTO.From;
            this.To = DTO.To;
            this.DiscountPercentage = DTO.DiscountPercentage;
            this.Description = DTO.Description;
        }
    }


    static public int? Insert(DiscountDTO DTO)
    {
        int? ID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DiscountType", DTO.DiscountType);
                    Command.Parameters.AddWithValue("@From", DTO.From);
                    Command.Parameters.AddWithValue("@To", DTO.To);
                    Command.Parameters.AddWithValue("@DiscountPercentage", DTO.DiscountPercentage);
                    if(string.IsNullOrEmpty(DTO.Description))
                        Command.Parameters.AddWithValue("@Description",DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Description", DTO.Description);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int Temp))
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
    static public bool Update(DiscountDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateDiscount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DiscountID", DTO.DiscountID);
                    Command.Parameters.AddWithValue("@From", DTO.From);
                    Command.Parameters.AddWithValue("@To", DTO.To);
                    Command.Parameters.AddWithValue("@DiscountPercentage", DTO.DiscountPercentage);
                    if(string.IsNullOrEmpty(DTO.Description))
                        Command.Parameters.AddWithValue("@Description", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Description", DTO.Description); 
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



    static public bool Delete(int DiscountID)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteDiscount", Connection))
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

    static public DiscountDTO Find(int DiscountID)
    {
        DiscountDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindDiscountByDiscountID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DiscountID", DiscountID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new DiscountDTO();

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


    public class ListDiscountDTO : DiscountDTO
    {
        public string DiscountTypeName { get; set; }    
    }

    static public List<ListDiscountDTO> List()
    {
        List<ListDiscountDTO> liDTO = new List<ListDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListDiscounts", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            ListDiscountDTO DTO = new ListDiscountDTO();

                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.DiscountType = (short)Reader["DiscountType"];
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
                            DTO.DiscountTypeName = (string)Reader["DiscountTypeName"];
                            if (Reader["Description"] == DBNull.Value)
                                DTO.Description = null;
                            else 
                                DTO.Description = (string)Reader["Description"];
                            liDTO.Add(DTO);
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
    async static public Task<List<ListDiscountDTO>> ListAsync()
    {
        List<ListDiscountDTO> liDTO = new List<ListDiscountDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListDiscounts", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            ListDiscountDTO DTO = new ListDiscountDTO();

                            DTO.DiscountID = (int)Reader["DiscountID"];
                            DTO.DiscountType = (short)Reader["DiscountType"];
                            DTO.From = (DateTime)Reader["From"];
                            DTO.To = (DateTime)Reader["To"];
                            DTO.DiscountPercentage = (double)Reader["DiscountPercentage"];
                            DTO.DiscountTypeName = (string)Reader["DiscountTypeName"];
                            DTO.Description  = (string)Reader["Description"];
                            liDTO.Add(DTO);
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

