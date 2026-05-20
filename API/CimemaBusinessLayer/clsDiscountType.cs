using static clsDiscountTypeData;

public class clsDiscountType
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public short id { get; private set; }
    public string Discount { get; set; }

    public clsDiscountTypeData.DiscountTypeDTO DTO
    {
        get
        {
            clsDiscountTypeData.DiscountTypeDTO DTO = new clsDiscountTypeData.DiscountTypeDTO();
            DTO.id = this.id;
            DTO.Discount = this.Discount;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(DiscountTypeDTO DTO)
    {
        this.Discount = DTO.Discount;
    }
    static public List<clsDiscountTypeData.DiscountTypeDTO> List()
    {
        return clsDiscountTypeData.List();
    }

    async static public Task<List<clsDiscountTypeData.DiscountTypeDTO>> ListAsync()
    {
        return await clsDiscountTypeData.ListAsync();
    }

}

