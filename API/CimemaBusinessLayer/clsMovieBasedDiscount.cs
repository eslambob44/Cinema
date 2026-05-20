using static clsMovieBasedDiscountData;

public class clsMovieBasedDiscount:clsDiscount
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public int id { get; private set; }
    public int DiscountID { get; set; }
    public long MovieID { get; set; }

    public clsMovie Movie { get; } 

    override public clsMovieBasedDiscountData.MovieBasedDiscountDTO DTO
    {
        get
        {
            
            clsMovieBasedDiscountData.MovieBasedDiscountDTO DTO 
                = new clsMovieBasedDiscountData.MovieBasedDiscountDTO(base.DTO);
           
            DTO.id = this.id;
            DTO.DiscountID = this.DiscountID;
            DTO.MovieID = this.MovieID;
            
            return DTO;
        }
    }
    private short _DiscountType;
    public override short DiscountType { get => 2; }

    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(MovieBasedDiscountDTO DTO)
    {
        base.CopyFromDTO(DTO);
        this.DiscountID = DTO.DiscountID;
        this.MovieID = DTO.MovieID;

    }
    sealed override protected bool _AddNew()
    {
        (int? id, int? DiscountID) id  = clsMovieBasedDiscountData.Insert(this.DTO);
        if (id.id != null)
        {
            this.id = id.id.Value;
            this.DiscountID = id.DiscountID.Value;
            return true;
        }
        else return false;
    }
    public clsMovieBasedDiscount()
    {
        _Mode = enMode.AddNew;
    }
    sealed override protected bool _Update()
    {
        return clsMovieBasedDiscountData.Update(DTO);
    }

    static public bool Delete(int id)
    {
        return clsMovieBasedDiscountData.Delete(id);
    }
    static public bool DeleteByDiscountID(int DiscountID)
    {
        return clsMovieBasedDiscountData.DeleteByDiscountID( DiscountID);
    }


    static public clsMovieBasedDiscount Find(int id)
    {
        clsMovieBasedDiscountData.MovieBasedDiscountDTO DTO = clsMovieBasedDiscountData.Find(id);

        if (DTO != null)
        {
            return new clsMovieBasedDiscount(DTO);
        }
        else return null;
    }

    static public clsMovieBasedDiscount FindByDiscountID(int DiscountID)
    {
        clsMovieBasedDiscountData.MovieBasedDiscountDTO DTO = clsMovieBasedDiscountData.FindByDiscountID( DiscountID);

        if (DTO != null)
        {
            return new clsMovieBasedDiscount(DTO);
        }
        else return null;
    }

    private clsMovieBasedDiscount(MovieBasedDiscountDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.CopyFromDTO(DTO);
        Movie = clsMovie.Find(MovieID);

    }

    static public List<clsMovieBasedDiscountData.MovieBasedDiscountDTO> List()
    {
        return clsMovieBasedDiscountData.List();
    }

    async static public Task<List<clsMovieBasedDiscountData.MovieBasedDiscountDTO>> ListAsync()
    {
        return await clsMovieBasedDiscountData.ListAsync();
    }
    override public bool Save()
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

