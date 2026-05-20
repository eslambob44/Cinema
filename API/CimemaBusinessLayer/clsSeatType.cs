using static clsSeatTypeData;

public class clsSeatType
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public byte id { get; private set; }
    public string SeatType { get; set; }
    public byte AdditionalCost { get; set; }

    public clsSeatTypeData.SeatTypeDTO DTO
    {
        get
        {
            clsSeatTypeData.SeatTypeDTO DTO = new clsSeatTypeData.SeatTypeDTO();
            DTO.id = this.id;
            DTO.SeatType = this.SeatType;
            DTO.AdditionalCost = this.AdditionalCost;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(SeatTypeDTO DTO)
    {
        this.SeatType = DTO.SeatType;
        this.AdditionalCost = DTO.AdditionalCost;
    }
    private bool _AddNew()
    {
        byte? id = clsSeatTypeData.Insert(this.DTO);
        if (id != null)
        {
            this.id = id.Value;
            return true;
        }
        else return false;
    }
    public clsSeatType()
    {
        _Mode = enMode.AddNew;
    }
    private bool _Update()
    {
        return clsSeatTypeData.Update(DTO);
    }

    static public bool Delete(byte id)
    {
        return clsSeatTypeData.Delete(id);
    }
    static public bool Delete(string SeatType)
    {
        return clsSeatTypeData.Delete(SeatType);
    }


    static public clsSeatType Find(byte id)
    {
        clsSeatTypeData.SeatTypeDTO DTO = clsSeatTypeData.Find(id);

        if (DTO != null)
        {
            return new clsSeatType(DTO);
        }
        else return null;
    }

    static public clsSeatType Find(string SeatType)
    {
        clsSeatTypeData.SeatTypeDTO DTO = clsSeatTypeData.Find(SeatType);

        if (DTO != null)
        {
            return new clsSeatType(DTO);
        }
        else return null;
    }

    private clsSeatType(SeatTypeDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.SeatType = DTO.SeatType;
        this.AdditionalCost = DTO.AdditionalCost;

    }

    static public List<clsSeatTypeData.SeatTypeDTO> List()
    {
        return clsSeatTypeData.List();
    }

    async static public Task<List<clsSeatTypeData.SeatTypeDTO>> ListAsync()
    {
        return await clsSeatTypeData.ListAsync();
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

    static public bool IsSeatTypeUsedBefore(string SeatType)
    {
        return clsSeatTypeData.IsSeatTypeUsedBefore(SeatType);
    }
}

