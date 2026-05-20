
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsUserData
{
    static public event Action<Exception> OnErrorOccur;
    public class UserDTO
    {
        public short UserID { get; set; }
        public string UserName { get; set; }
        public short RoleID { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
    static public short? Insert(UserDTO DTO , string HashedPassword , int Code)
    {
        short? ID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserName", DTO.UserName);
                    Command.Parameters.AddWithValue("@HashedPassword", HashedPassword);
                    Command.Parameters.AddWithValue("@RoleID", DTO.RoleID);
                    Command.Parameters.AddWithValue("@Email", DTO.Email);
                    Command.Parameters.AddWithValue("@IsActive", DTO.IsActive);
                    Command.Parameters.AddWithValue("@EmailCode", Code);
                    Connection.Open();
                    object Result = Command.ExecuteScalar();
                    if (Result != null && short.TryParse(Result.ToString(), out short Temp))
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
    static public bool Update(UserDTO DTO)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserID", DTO.UserID);
                    Command.Parameters.AddWithValue("@UserName", DTO.UserName);
                    Command.Parameters.AddWithValue("@RoleID", DTO.RoleID);
                    Command.Parameters.AddWithValue("@Email", DTO.Email);
                    Command.Parameters.AddWithValue("@IsActive", DTO.IsActive); Connection.Open();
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
    static public bool Delete(short UserID)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteUserByUserID", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"UserID", UserID);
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
    static public bool Delete(string UserName)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteUserByUserName", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"UserName", UserName);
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
    static public bool DeleteEmail(string Email)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteUserByEmail", Connection))
                {
                    Command.CommandType = System.Data.CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue(@"Email", Email);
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

    static public UserDTO Find(short UserID)
    {
        UserDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindUserByUserID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new UserDTO();

                            DTO.UserID = (short)Reader["UserID"];
                            DTO.UserName = (string)Reader["UserName"];
                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Email = (string)Reader["Email"];
                            DTO.IsActive = (bool)Reader["IsActive"];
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
    static public UserDTO Login(string UserName, string Password)
    {
        UserDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_Login", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserName", UserName);
                    Command.Parameters.AddWithValue("@Password" , Password);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new UserDTO();

                            DTO.UserID = (short)Reader["UserID"];
                            DTO.UserName = (string)Reader["UserName"];
                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Email = (string)Reader["Email"];
                            DTO.IsActive = (bool)Reader["IsActive"];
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
    static public UserDTO FindEmail(string Email)
    {
        UserDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindUserByEmail", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Email", Email);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new UserDTO();

                            DTO.UserID = (short)Reader["UserID"];
                            DTO.UserName = (string)Reader["UserName"];
                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Email = (string)Reader["Email"];
                            DTO.IsActive = (bool)Reader["IsActive"];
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
    static public List<UserDTO> List()
    {
        List<UserDTO> liDTO = new List<UserDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListUsers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        while (Reader.Read())
                        {
                            UserDTO DTO = new UserDTO();

                            DTO.UserID = (short)Reader["UserID"];
                            DTO.UserName = (string)Reader["UserName"];
                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Email = (string)Reader["Email"];
                            DTO.IsActive = (bool)Reader["IsActive"]; liDTO.Add(DTO);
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
    async static public Task<List<UserDTO>> ListAsync()
    {
        List<UserDTO> liDTO = new List<UserDTO>();
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ListUsers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Connection.Open();
                    using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                    {
                        while (Reader.Read())
                        {
                            UserDTO DTO = new UserDTO();

                            DTO.UserID = (short)Reader["UserID"];
                            DTO.UserName = (string)Reader["UserName"];
                            DTO.RoleID = (short)Reader["RoleID"];
                            DTO.Email = (string)Reader["Email"];
                            DTO.IsActive = (bool)Reader["IsActive"]; liDTO.Add(DTO);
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



    static public bool IsUserIDBefore(short UserID)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsUserIDExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserID", UserID);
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

    static public bool IsUserNameUsedBefore(string UserName)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsUserNameUsedBeforeInUsers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserName", UserName);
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
    static public bool IsEmailUsedBefore(string Email)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmailUsedBeforeInUsers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Email", Email);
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

    static public bool ChangeUserPassword(short UserID , string OldPassword , string NewPassword)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ChangeUserPassword", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@OldPassword", OldPassword);
                    Command.Parameters.AddWithValue("@NewPassword", NewPassword);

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

    static public bool ChangeUserPassword(string Email , int Code, string NewPassword)
    {
        bool IsUpdated = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ChangeUserPasswordByEmail", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Email", Email);
                    Command.Parameters.AddWithValue("@Code", Code);
                    Command.Parameters.AddWithValue("@NewPassword", NewPassword);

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


}

