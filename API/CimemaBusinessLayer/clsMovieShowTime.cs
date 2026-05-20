using System.Threading.Tasks;
using static clsMovieShowTimeData;

public class clsMovieShowTime
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public long id { get; private set; }
    public long MovieID { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public double TicketPrice { get; set; }

    public clsMovieShowTimeData.MovieShowTimeDTO DTO
    {
        get
        {
            clsMovieShowTimeData.MovieShowTimeDTO DTO = new clsMovieShowTimeData.MovieShowTimeDTO();
            DTO.id = this.id;
            DTO.MovieID = this.MovieID;
            DTO.Start = this.Start;
            DTO.End = this.End;
            DTO.TicketPrice = this.TicketPrice;
            return DTO;
        }
    }

    public string ApiKey { get; }

    /// <summary>
    /// Copy data from DTO except id
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(MovieShowTimeDTO DTO)
    {
        this.MovieID = DTO.MovieID;
        this.Start = DTO.Start;
        this.End = DTO.End;
        this.TicketPrice = DTO.TicketPrice;
    }

    async private Task<bool> _CheckIfMovieValid(long MovieID)
    {
        clsMovie Movie = clsMovie.Find(MovieID);
        if (Movie == null)
        {
            if (!await clsMovie.AddNew(ApiKey, MovieID))
            {
                return false;
            }
            Movie = clsMovie.Find(MovieID);
        }

        if (Movie.ReleaseDate.AddSeconds(-Movie.ReleaseDate.Second) > 
            this.Start.AddSeconds(-this.Start.Second)) return false;


        return true;
    }
    private async Task<bool> _AddNew()
    {

        if (!await _CheckIfMovieValid(MovieID)) return false;

        this.Start = new DateTime(Start.Year, Start.Month, Start.Day, Start.Hour, Start.Minute, 0);
        this.End = new DateTime(End.Year, End.Month, End.Day, End.Hour, End.Minute, 0);
        long? id = clsMovieShowTimeData.Insert(this.DTO);
        if (id != null)
        {
            this.id = id.Value;
            return true;
        }
        else return false;
    }
    public clsMovieShowTime(string ApiKey)
    {
        _Mode = enMode.AddNew;
        this.ApiKey = ApiKey;
    }
    private bool _Update()
    {
        this.Start = new DateTime(Start.Year, Start.Month, Start.Day, Start.Hour, Start.Minute, 0);
        this.End = new DateTime(End.Year, End.Month, End.Day, End.Hour, End.Minute, 0);
        return clsMovieShowTimeData.Update(DTO);
    }

    static public bool Delete(long id)
    {
        return clsMovieShowTimeData.Delete(id);
    }


    static public clsMovieShowTime Find(long id)
    {
        clsMovieShowTimeData.MovieShowTimeDTO DTO = clsMovieShowTimeData.Find(id);

        if (DTO != null)
        {
            return new clsMovieShowTime(DTO);
        }
        else return null;
    }

    private clsMovieShowTime(MovieShowTimeDTO DTO)
    {
        _Mode = enMode.Update;
        this.id = DTO.id;
        this.MovieID = DTO.MovieID;
        this.Start = DTO.Start;
        this.End = DTO.End;
        this.TicketPrice = DTO.TicketPrice;

    }

    static public List<(MovieShowTimeDTO ShowTime, string MovieName)> List()
    {
        return clsMovieShowTimeData.List();
    }

    async static public Task<List<(MovieShowTimeDTO ShowTime, string MovieName)>> ListAsync()
    {
        return await clsMovieShowTimeData.ListAsync();
    }


    public async Task<bool> SaveAsync()
    {
        switch (_Mode)
        {
            case enMode.AddNew:
                if (await _AddNew())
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

    static public List<MovieShowTimeDTO> GetShowTimesInDay(DateTime day)
    {
        return clsMovieShowTimeData.GetShowTimesInDay(day);
    }
    static public List<MovieShowTimeDTO> GetTimesOverlappingWithStartAndEndTimes(DateTime start, DateTime end)
    {
        return clsMovieShowTimeData.GetTimesOverlappingWithStartAndEndTimes(start, end);
    }
}

