
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsRoleData
{
    static public event Action<Exception> OnErrorOccur;
    public class RoleDTO
    {
        public short RoleID { get; set; }
        public string Role { get; set; }
    }

    static public RoleDTO Find(short RoleID)
    {
        RoleDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindRoleByRoleID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@RoleID", RoleID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new RoleDTO();

                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Role = (string)Reader["Role"];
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
    static public RoleDTO Find(string Role)
    {
        RoleDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindRoleByRole", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Role", Role);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new RoleDTO();

                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Role = (string)Reader["Role"];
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

    static public List<RoleDTO> List()
    {
        List<RoleDTO> liDTO = new List<RoleDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListRoles", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            RoleDTO DTO = new RoleDTO();

                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Role = (string)Reader["Role"]; liDTO.Add(DTO);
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
    async static public Task<List<RoleDTO>> ListAsync()
    {
        List<RoleDTO> liDTO = new List<RoleDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListRoles", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            RoleDTO DTO = new RoleDTO();

                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Role = (string)Reader["Role"]; liDTO.Add(DTO);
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

