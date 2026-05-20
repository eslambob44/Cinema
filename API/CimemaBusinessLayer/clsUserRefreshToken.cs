using static clsUserRefreshTokenData;

public class clsUserRefreshToken
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public long id { get; private set; }
    public string Token { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; }
    public short UserID {  get; set; }  

    public clsUserRefreshTokenData.UserRefreshTokenDTO DTO
    {
        get
        {
            clsUserRefreshTokenData.UserRefreshTokenDTO DTO = new clsUserRefreshTokenData.UserRefreshTokenDTO();
            DTO.id = this.id;
            DTO.Token = this.Token;
            DTO.ExpirationDate = this.ExpirationDate;
            DTO.IsActive = this.IsActive;
            DTO.UserID = this.UserID;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(UserRefreshTokenDTO DTO)
    {
        this.Token = DTO.Token;
        this.ExpirationDate = DTO.ExpirationDate;
        this.IsActive = DTO.IsActive;
        this.UserID = DTO.UserID;
    }
    private bool _AddNew()
    {
        long? id = clsUserRefreshTokenData.Insert(this.DTO );
        if (id != null)
        {
            this.id = id.Value;
            return true;
        }
        else return false;
    }
    public clsUserRefreshToken()
    {
        _Mode = enMode.AddNew;
    }

    static public bool Delete(short UserID)
    {
        return clsUserRefreshTokenData.Delete(UserID);
    }



    static public clsUserRefreshToken Find(string Token)
    {
        clsUserRefreshTokenData.UserRefreshTokenDTO DTO = clsUserRefreshTokenData.Find(Token);

        if (DTO != null)
        {
            return new clsUserRefreshToken(DTO);
        }
        else return null;
    }

    private clsUserRefreshToken(UserRefreshTokenDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.Token = DTO.Token;
        this.ExpirationDate = DTO.ExpirationDate;
        this.IsActive = DTO.IsActive;
        this.UserID = DTO.UserID;
    }


    static public bool IsTokenUsedBefore(string Token)
    {
        return clsUserRefreshTokenData.IsTokenUsedBefore(Token);
    }

    public bool Save()
    {
        switch (_Mode)
        {
            case enMode.AddNew:
                if (_AddNew())
                {
                    _Mode = enMode.Update;
                    return true;
                }
                else return false;
            default: return false;
        }
    }
}

