using static clsShowTimeBasedDiscountData;

public class clsShowTimeBasedDiscount:clsDiscount
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public int id { get; private set; }
    public TimeOnly TimeFrom { get; set; }
    public TimeOnly TimeTo { get; set; }

    override public clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO DTO
    {
        get
        {
            clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO DTO 
                = new clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO(base.DTO);
            DTO.id = this.id;

            DTO.TimeFrom = this.TimeFrom;
            DTO.TimeTo = this.TimeTo;
            return DTO;
        }
    }

    public override short DiscountType => 4;

    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(ShowTimeBasedDiscountDTO DTO)
    {
        base.CopyFromDTO(DTO);
        this.TimeFrom = DTO.TimeFrom;
        this.TimeTo = DTO.TimeTo;
    }
    sealed override protected bool _AddNew()
    {
        this.TimeFrom = new TimeOnly(TimeFrom.Hour, TimeFrom.Minute, 0);
        this.TimeTo = new TimeOnly(TimeFrom.Hour , TimeFrom.Minute , 0);
        (int? id , int? DiscountID) Value = clsShowTimeBasedDiscountData.Insert(this.DTO);
        if (Value.id != null)
        {
            this.id =Value. id.Value;
            this.DiscountID = Value.DiscountID.Value;
            return true;
        }
        else return false;
    }
    public clsShowTimeBasedDiscount()
    {
        _Mode = enMode.AddNew;
    }
    sealed override protected bool _Update()
    {
        this.TimeFrom = new TimeOnly(TimeFrom.Hour, TimeFrom.Minute, 0);
        this.TimeTo = new TimeOnly(TimeFrom.Hour, TimeFrom.Minute, 0);
        return clsShowTimeBasedDiscountData.Update(DTO);
    }

    static public bool Delete(int id)
    {
        return clsShowTimeBasedDiscountData.Delete(id);
    }

    static public bool DeleteByDiscountID(int DiscountID)
    {
        return clsShowTimeBasedDiscountData.DeleteByDiscountID(DiscountID);
    }


    static public clsShowTimeBasedDiscount Find(int id)
    {
        clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO DTO = clsShowTimeBasedDiscountData.Find(id);

        if (DTO != null)
        {
            return new clsShowTimeBasedDiscount(DTO);
        }
        else return null;
    }

    static public clsShowTimeBasedDiscount FindByDiscountID(int DiscountID)
    {
        clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO DTO = clsShowTimeBasedDiscountData.FindByDiscountID(DiscountID);

        if (DTO != null)
        {
            return new clsShowTimeBasedDiscount(DTO);
        }
        else return null;
    }

    private clsShowTimeBasedDiscount(ShowTimeBasedDiscountDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.DiscountID = DTO.DiscountID;
        this.CopyFromDTO(DTO);

    }

    static public List<clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO> List()
    {
        return clsShowTimeBasedDiscountData.List();
    }

    async static public Task<List<clsShowTimeBasedDiscountData.ShowTimeBasedDiscountDTO>> ListAsync()
    {
        return await clsShowTimeBasedDiscountData.ListAsync();
    }
    sealed override public bool Save()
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

