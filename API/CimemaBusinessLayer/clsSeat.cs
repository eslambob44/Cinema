using static clsSeatData;

public class clsSeat
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public short SeatID { get; private set; }
    public string SeatRow { get; set; }
    public byte SeatType { get; set; }
    public clsSeatType SeatTypeObject { get; private set; }

    public enum enIsLocked { Available = 1 , LockedForMaintinance  = 2 , LockedForRepair = 3 }
    public enIsLocked IsLocked { get; set; }
    public byte SeatNumber { get; set; }

    public clsSeatData.SeatDTO DTO
    {
        get
        {
            clsSeatData.SeatDTO DTO = new clsSeatData.SeatDTO();
            DTO.SeatID = this.SeatID;
            DTO.SeatRow = this.SeatRow;
            DTO.SeatType = this.SeatType;
            DTO.IsLocked = (byte)this.IsLocked;
            DTO.SeatNumber = this.SeatNumber;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except SeatID
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(SeatDTO DTO)
    {
        this.SeatRow = DTO.SeatRow;
        this.SeatType = DTO.SeatType;
        this.IsLocked = (enIsLocked)DTO.IsLocked;
        this.SeatNumber = DTO.SeatNumber;
    }
    //private bool _Update()
    //{
    //    return clsSeatData.Update(DTO);
    //}

    static public clsSeat Find(short SeatID)
    {
        clsSeatData.SeatDTO DTO = clsSeatData.Find(SeatID);

        if (DTO != null)
        {
            return new clsSeat(DTO);
        }
        else return null;
    }


    static public clsSeat Find(string SeatFullName)
    {
        if (SeatFullName.Length == 2 && SeatFullName[0] is char && byte.TryParse(SeatFullName.Substring(1), out byte Temp))
        {
            return Find(SeatFullName[0].ToString(), Temp);
        }
        else return null;
    }

    static public clsSeat Find(string SeatRow, byte SeatNumber)
    {
        clsSeatData.SeatDTO DTO = clsSeatData.Find(SeatRow, SeatNumber);

        if (DTO != null)
        {
            return new clsSeat(DTO);
        }
        else return null;
    }

    private clsSeat(SeatDTO DTO)
    {
        _Mode = enMode.Update;
        this.SeatID = DTO.SeatID;
        this.SeatRow = DTO.SeatRow;
        this.SeatType = DTO.SeatType;
        this.IsLocked = (enIsLocked)DTO.IsLocked;
        this.SeatNumber = DTO.SeatNumber;
        SeatTypeObject = clsSeatType.Find(SeatType);

    }

    static public List<clsSeatData.SeatDTO> List()
    {
        return clsSeatData.List();
    }

    async static public Task<List<clsSeatData.SeatDTO>> ListAsync()
    {
        return await clsSeatData.ListAsync();
    }

    static public bool UpdateSeatType(short SeatID , byte SeatType)
    {
        return clsSeatData.UpdateSeatType(SeatID, SeatType);
    }

    public bool UpdateSeatType()
    {
        if (clsSeatData.UpdateSeatType(SeatID, SeatType))
        {
            SeatTypeObject = clsSeatType.Find(SeatType);
            return true;
        }
        else return false;
    }

    static public bool UpdateSeatAvailability(short SeatID , enIsLocked IsLocked)
    {
        return clsSeatData.UpdateSeatAvailability(SeatID, (byte)IsLocked);
    }
    
    public bool UpdateSeatAvailability(short seatID)
    {
        return clsSeatData.UpdateSeatAvailability(SeatID, (byte)IsLocked);
    }

    async static public Task<List<UrgentLockBookingsDTO>> UrgentLock(short SeatID , DateTime DateFrom , DateTime DateTo)
    {
        return await clsSeatData.UrgentLock(SeatID , DateFrom , DateTo);
    }



    //public bool Save()
    //{
    //    switch (_Mode)
    //    {

    //        case enMode.Update:
    //            return _Update();

    //        default: return false;
    //    }
    //}
}

