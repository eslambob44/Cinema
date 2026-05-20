
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsDiscountTypeData
{
    static public event Action<Exception> OnErrorOccur;
    public class DiscountTypeDTO
    {
        public short id { get; set; }
        public string Discount { get; set; }
    }
    static public List<DiscountTypeDTO> List()
    {
        List<DiscountTypeDTO> liDTO = new List<DiscountTypeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListDiscountTypes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            DiscountTypeDTO DTO = new DiscountTypeDTO();

                            DTO.id = (short)Reader["id"];
                            DTO.Discount = (string)Reader["Discount"]; liDTO.Add(DTO);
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
    async static public Task<List<DiscountTypeDTO>> ListAsync()
    {
        List<DiscountTypeDTO> liDTO = new List<DiscountTypeDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListDiscountTypes", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            DiscountTypeDTO DTO = new DiscountTypeDTO();

                            DTO.id = (short)Reader["id"];
                            DTO.Discount = (string)Reader["Discount"]; liDTO.Add(DTO);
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

