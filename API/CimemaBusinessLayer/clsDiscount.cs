using static clsDiscountData;


abstract public class clsDiscount
{

    

    protected enum enMode { AddNew, Update };
    protected enMode _Mode;
    public int DiscountID { get; protected set; }
    public abstract short DiscountType { get;  }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public double DiscountPercentage { get; set; }
    public string Description { get;set; }

    virtual public clsDiscountData.DiscountDTO DTO
    {
        get
        {
            clsDiscountData.DiscountDTO DTO = new clsDiscountData.DiscountDTO();
            DTO.DiscountID = this.DiscountID;
            DTO.DiscountType = (short)this.DiscountType;
            DTO.From = this.From;
            DTO.To = this.To;
            DTO.DiscountPercentage = this.DiscountPercentage;
            DTO.Description = this.Description;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except DiscountID
    /// </summary>
    /// <param name="DTO"></param>
     public void CopyFromDTO(DiscountDTO DTO)
    {
        this.From = DTO.From;
        this.To = DTO.To;
        this.DiscountPercentage = DTO.DiscountPercentage;
        this.Description = DTO.Description;
    }
    virtual protected bool _AddNew()
    {
        int? DiscountID = clsDiscountData.Insert(this.DTO);
        if (DiscountID != null)
        {
            this.DiscountID = DiscountID.Value;
            return true;
        }
        else return false;
    }
    public clsDiscount()
    {
        _Mode = enMode.AddNew;
    }
    virtual protected bool _Update()
    {
        return clsDiscountData.Update(DTO);
    }

    static public bool Delete(int DiscountID)
    {
        return clsDiscountData.Delete(DiscountID);
    }

    static public DiscountDTO Find(int DiscountID)
    {
        return clsDiscountData.Find(DiscountID);
    }


    //private clsDiscount(DiscountDTO DTO)
    //{
    //    _Mode = enMode.Update;
    //    this.DiscountID = DTO.DiscountID;
    //    this.DiscountType = (enDiscountType)DTO.DiscountType;
    //    this.From = DTO.From;
    //    this.To = DTO.To;
    //    this.DiscountPercentage = DTO.DiscountPercentage;

    //}

    static public List<clsDiscountData.ListDiscountDTO> List()
    {
        return clsDiscountData.List();
    }

    async static public Task<List<clsDiscountData.ListDiscountDTO>> ListAsync()
    {
        return await clsDiscountData.ListAsync();
    }
    virtual public bool Save()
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

