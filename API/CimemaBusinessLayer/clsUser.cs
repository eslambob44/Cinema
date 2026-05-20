using static clsUserData;

public class clsUser
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public short UserID { get; private set; }
    public string UserName { get; set; }

    public short RoleID { get; set; }

    public clsRole Role { get; }

    public string Email { get; set; }
    public bool IsActive { get; set; }



    public string Password { private get; set; }
    public int Code { private get; set; }

    public clsUserData.UserDTO DTO
    {
        get
        {
            clsUserData.UserDTO DTO = new clsUserData.UserDTO();
            DTO.UserID = this.UserID;
            DTO.UserName = this.UserName;
            DTO.RoleID = this.RoleID;
            DTO.Email = this.Email;
            DTO.IsActive = this.IsActive;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except UserID
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(UserDTO DTO)
    {
        this.UserName = DTO.UserName;
        this.RoleID = DTO.RoleID;
        this.Email = DTO.Email;
        this.IsActive = DTO.IsActive;
    }
    private bool _AddNew()
    {
        if (string.IsNullOrEmpty(Password)) return false;
        short? UserID = clsUserData.Insert(this.DTO ,Utility.clsCryptography.Hash(Password) , Code );
        if (UserID != null)
        {
            this.UserID = UserID.Value;
            return true;
        }
        else return false;
    }
    public clsUser()
    {
        _Mode = enMode.AddNew;
    }
    private bool _Update()
    {
        return clsUserData.Update(DTO);
    }

    static public bool Delete(short UserID)
    {
        return clsUserData.Delete(UserID);
    }
    static public bool Delete(string UserName)
    {
        return clsUserData.Delete(UserName);
    }
    static public bool DeleteEmail(string Email)
    {
        return clsUserData.DeleteEmail(Email);
    }


    static public clsUser Find(short UserID)
    {
        clsUserData.UserDTO DTO = clsUserData.Find(UserID);

        if (DTO != null)
        {
            return new clsUser(DTO);
        }
        else return null;
    }

    static public clsUser Login(string UserName , string Password)
    {
        Password = Utility.clsCryptography.Hash(Password);
        clsUserData.UserDTO DTO = clsUserData.Login(UserName , Password);

        if (DTO != null)
        {
            return new clsUser(DTO);
        }
        else return null;
    }

    static public clsUser FindEmail(string Email)
    {
        clsUserData.UserDTO DTO = clsUserData.FindEmail(Email);

        if (DTO != null)
        {
            return new clsUser(DTO);
        }
        else return null;
    }

    private clsUser(UserDTO DTO)
    {
        _Mode = enMode.Update;
        this.UserID = DTO.UserID;
        this.UserName = DTO.UserName;

        this.RoleID = DTO.RoleID;
        this.Email = DTO.Email;
        this.IsActive = DTO.IsActive;
        this.Role = clsRole.Find(RoleID);

    }

    static public List<clsUserData.UserDTO> List()
    {
        return clsUserData.List();
    }

    async static public Task<List<clsUserData.UserDTO>> ListAsync()
    {
        return await clsUserData.ListAsync();
    }

    static public bool IsUserNameUsedBefore(string UserName)
    {
        return clsUserData.IsUserNameUsedBefore(UserName);
    }
    static public bool IsEmailUsedBefore(string Email)
    {
        return clsUserData.IsEmailUsedBefore(Email);
    }

    static public bool IsUserIDExists(short UserID)
    {
        return clsUserData.IsUserIDBefore(UserID);
    }

    static public bool ChangePassword(short UserID , string OldPassword , string NewPassword)
    {
        OldPassword = Utility.clsCryptography.Hash(OldPassword);
        NewPassword = Utility.clsCryptography.Hash(NewPassword);


        return clsUserData.ChangeUserPassword(UserID, OldPassword, NewPassword);
    }

    static public bool ChangePassword(string Email , int VeficationCode , string NewPassword)
    {
        NewPassword = Utility.clsCryptography .Hash(NewPassword);
        return clsUserData.ChangeUserPassword(Email , VeficationCode , NewPassword);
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
            case enMode.Update:
                return _Update();

            default: return false;
        }
    }
}

