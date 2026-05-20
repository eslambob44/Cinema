using static clsGenraData;

public class clsGenra
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public short GenraID { get; set; }
    public string GenraName { get; set; }

    public clsGenraData.GenraDTO DTO
    {
        get
        {
            clsGenraData.GenraDTO DTO = new clsGenraData.GenraDTO();
            DTO.GenraID = this.GenraID;
            DTO.GenraName = this.GenraName;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except GenraID
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(GenraDTO DTO)
    {
        this.GenraName = DTO.GenraName;
    }

    static public clsGenra Find(short GenraID)
    {
        clsGenraData.GenraDTO DTO = clsGenraData.Find(GenraID);

        if (DTO != null)
        {
            return new clsGenra(DTO);
        }
        else return null;
    }

    static public clsGenra Find(string GenraName)
    {
        clsGenraData.GenraDTO DTO = clsGenraData.Find(GenraName);

        if (DTO != null)
        {
            return new clsGenra(DTO);
        }
        else return null;
    }

    private clsGenra(GenraDTO DTO)
    {
        _Mode = enMode.Update;
        this.GenraID = DTO.GenraID;
        this.GenraName = DTO.GenraName;

    }

    static public List<clsGenraData.GenraDTO> List()
    {
        return clsGenraData.List();
    }

    async static public Task<List<clsGenraData.GenraDTO>> ListAsync()
    {
        return await clsGenraData.ListAsync();
    }

}

