
using CinamaDataAccessLayer;
using System.Data;
using System.Data.SqlClient;

static public class clsEmailVerificationData
    {
        static public event Action<Exception> OnErrorOccur;
public class EmailVerificationDTO{public int id {get;set;}
public string Email {get;set;}
public int Code {get;set;}
public DateTime ExpirationDate {get;set;}
}
static public int? Insert(EmailVerificationDTO DTO)
        {
            int? ID = null;
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_AddNewEmailVerification", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        
 Command.Parameters.AddWithValue("@Email" , DTO.Email);
 Command.Parameters.AddWithValue("@Code" , DTO.Code);
 Command.Parameters.AddWithValue("@ExpirationDate" , DTO.ExpirationDate);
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

	}

