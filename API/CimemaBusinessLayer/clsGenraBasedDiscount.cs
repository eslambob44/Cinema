using static clsGenraBasedDiscountData;

public class clsGenraBasedDiscount:clsDiscount
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public int id { get; private set; }
    public short GenraID { get; set; }

    public clsGenra Genra { get; }

   

    override public clsGenraBasedDiscountData.GenraBasedDiscountDTO DTO
    {
        get
        {
            clsGenraBasedDiscountData.GenraBasedDiscountDTO DTO 
                = new clsGenraBasedDiscountData.GenraBasedDiscountDTO(base.DTO);
            DTO.id = this.id;
            DTO.DiscountID = this.DiscountID;
            DTO.GenraID = this.GenraID;
            return DTO;
        }
    }

    public override short DiscountType { get => 3; }

    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(GenraBasedDiscountDTO DTO)
    {
        base.CopyFromDTO(DTO);
        this.DiscountID = DTO.DiscountID;
        this.GenraID = DTO.GenraID;
    }
    sealed override protected bool _AddNew()
    {
        (int? id , int? DiscountID) Value = clsGenraBasedDiscountData.Insert(this.DTO);
        if (Value.id != null)
        {
            this.id = Value.id.Value;
            this.DiscountID = Value.DiscountID.Value;
            return true;
        }
        else return false;
    }
    public clsGenraBasedDiscount()
    {
        _Mode = enMode.AddNew;
    }
    sealed override protected bool _Update()
    {
        return clsGenraBasedDiscountData.Update(DTO);
    }

    static public bool Delete(int id)
    {
        return clsGenraBasedDiscountData.Delete(id);
    }
    static public bool DeleteByDiscountID(int DiscountID)
    {
        return clsGenraBasedDiscountData.DeleteByDiscountID(DiscountID);
    }


    static public clsGenraBasedDiscount Find(int id)
    {
        clsGenraBasedDiscountData.GenraBasedDiscountDTO DTO = clsGenraBasedDiscountData.Find(id);

        if (DTO != null)
        {
            return new clsGenraBasedDiscount(DTO);
        }
        else return null;
    }

    static public clsGenraBasedDiscount FindByDiscountID(int DiscountID)
    {
        clsGenraBasedDiscountData.GenraBasedDiscountDTO DTO = clsGenraBasedDiscountData.FindByDiscountID(DiscountID);

        if (DTO != null)
        {
            return new clsGenraBasedDiscount(DTO);
        }
        else return null;
    }

    private clsGenraBasedDiscount(GenraBasedDiscountDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.DiscountID = DTO.DiscountID;
        this.CopyFromDTO(DTO);
        Genra = clsGenra.Find(GenraID);

    }

    static public List<clsGenraBasedDiscountData.GenraBasedDiscountDTO> List()
    {
        return clsGenraBasedDiscountData.List();
    }

    async static public Task<List<clsGenraBasedDiscountData.GenraBasedDiscountDTO>> ListAsync()
    {
        return await clsGenraBasedDiscountData.ListAsync();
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

