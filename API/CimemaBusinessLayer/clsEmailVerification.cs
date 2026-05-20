using static clsEmailVerificationData;

public class clsEmailVerification
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public int id { get; private set; }
    public string Email { get; set; }
    public int Code { get; set; }
    public DateTime ExpirationDate { get; set; }

    public clsEmailVerificationData.EmailVerificationDTO DTO
    {
        get
        {
            clsEmailVerificationData.EmailVerificationDTO DTO = new clsEmailVerificationData.EmailVerificationDTO();
            DTO.id = this.id;
            DTO.Email = this.Email;
            DTO.Code = this.Code;
            DTO.ExpirationDate = this.ExpirationDate;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(EmailVerificationDTO DTO)
    {
        this.Email = DTO.Email;
        this.Code = DTO.Code;
        this.ExpirationDate = DTO.ExpirationDate;
    }
    private bool _AddNew()
    {
        int? id = clsEmailVerificationData.Insert(this.DTO);
        if (id != null)
        {
            this.id = id.Value;
            return true;
        }
        else return false;
    }
    public clsEmailVerification()
    {
        _Mode = enMode.AddNew;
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

