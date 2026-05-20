using static clsRoleData;

public class clsRole
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public short RoleID { get; private set; }
    public string Role { get; set; }

    public clsRoleData.RoleDTO DTO
    {
        get
        {
            clsRoleData.RoleDTO DTO = new clsRoleData.RoleDTO();
            DTO.RoleID = this.RoleID;
            DTO.Role = this.Role;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except RoleID
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(RoleDTO DTO)
    {
        this.Role = DTO.Role;
    }

    static public clsRole Find(short RoleID)
    {
        clsRoleData.RoleDTO DTO = clsRoleData.Find(RoleID);

        if (DTO != null)
        {
            return new clsRole(DTO);
        }
        else return null;
    }

    static public clsRole Find(string Role)
    {
        clsRoleData.RoleDTO DTO = clsRoleData.Find(Role);

        if (DTO != null)
        {
            return new clsRole(DTO);
        }
        else return null;
    }

    private clsRole(RoleDTO DTO)
    {
        _Mode = enMode.Update;
        this.RoleID = DTO.RoleID;
        this.Role = DTO.Role;

    }

    static public List<clsRoleData.RoleDTO> List()
    {
        return clsRoleData.List();
    }

    async static public Task<List<clsRoleData.RoleDTO>> ListAsync()
    {
        return await clsRoleData.ListAsync();
    }


}

