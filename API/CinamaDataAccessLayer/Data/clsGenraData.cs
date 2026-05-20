
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsGenraData
{
    static public event Action<Exception> OnErrorOccur;
    public class GenraDTO
    {
        public short GenraID { get; set; }
        public string GenraName { get; set; }
    }

    static public GenraDTO Find(short GenraID)
    {
        GenraDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindGenraByGenraID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@GenraID", GenraID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new GenraDTO();

                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.GenraName = (string)Reader["GenraName"];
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
    static public GenraDTO Find(string GenraName)
    {
        GenraDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindGenraByGenraName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@GenraName", GenraName);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new GenraDTO();

                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.GenraName = (string)Reader["GenraName"];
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
    static public List<GenraDTO> List()
    {
        List<GenraDTO> liDTO = new List<GenraDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListGenras", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            GenraDTO DTO = new GenraDTO();

                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.GenraName = (string)Reader["GenraName"]; liDTO.Add(DTO);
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
    async static public Task<List<GenraDTO>> ListAsync()
    {
        List<GenraDTO> liDTO = new List<GenraDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListGenras", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            GenraDTO DTO = new GenraDTO();

                            DTO.GenraID = (short)Reader["GenraID"];
                            DTO.GenraName = (string)Reader["GenraName"]; liDTO.Add(DTO);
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

