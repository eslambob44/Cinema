
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsUserRefreshTokenData
{
    static public event Action<Exception> OnErrorOccur;
    public class UserRefreshTokenDTO
    {
        public long id { get; set; }
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public short UserID { get; set; }   
    }
    static public long? Insert(UserRefreshTokenDTO DTO )
    {
        long? ID = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewUserRefreshToken", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Token", DTO.Token);
                    Command.Parameters.AddWithValue("@ExpirationDate", DTO.ExpirationDate);
                    Command.Parameters.AddWithValue("@IsActive", DTO.IsActive);
                    Command.Parameters.AddWithValue("@UserID", DTO.UserID);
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
    static public bool Delete(short UserID)
    {
        bool IsDeleted = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteUserRefreshTokenByUserID", Connection))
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
    

    
    static public UserRefreshTokenDTO Find(string Token)
    {
        UserRefreshTokenDTO DTO = null;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindUserRefreshTokenByToken", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Token", Token);
                    Connection.Open();
                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            DTO = new UserRefreshTokenDTO();

                            DTO.id = (long)Reader["id"];
                            DTO.Token = (string)Reader["Token"];
                            DTO.ExpirationDate = (DateTime)Reader["ExpirationDate"];
                            DTO.IsActive = (bool)Reader["IsActive"];
                            DTO.UserID = (short)Reader["UserID"];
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
    static public bool IsTokenUsedBefore(string Token)
    {
        bool IsUsed = false;
        try
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsTokenUsedBeforeInRefreshTokens", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Token", Token);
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

