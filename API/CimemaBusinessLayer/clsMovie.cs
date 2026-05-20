using static clsMovieData;
using TMDbLib;
using TMDbLib.Client;
using TMDbLib.Objects.Movies;
using Utility;
using static clsMovieShowTimeData;
public class clsMovie
{

    enum enMode { AddNew, Update };
    private enMode _Mode;
    public long MovieID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Rating { get; set; }
    public int? AgeRating { get; set; }
    public string PosterPath { get; set; }
    public short DurationMinutes { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string[]  Genras { get; set; }

    public clsMovieData.MovieDTO DTO
    {
        get
        {
            clsMovieData.MovieDTO DTO = new clsMovieData.MovieDTO();
            DTO.MovieID = this.MovieID;
            DTO.Name = this.Name;
            DTO.Description = this.Description;
            DTO.Rating = this.Rating;
            DTO.AgeRating = this.AgeRating;
            DTO.PosterPath = this.PosterPath;
            DTO.DurationMinutes = this.DurationMinutes;
            DTO.ReleaseDate = this.ReleaseDate;
            DTO.Genras = this.Genras;
            return DTO;
        }
    }
    /// <summary>
    /// Copy data from DTO except MovieID
    /// </summary>
    /// <param name="DTO"></param>
    public void CopyFromDTO(MovieDTO DTO)
    {
        this.Name = DTO.Name;
        this.Description = DTO.Description;
        this.Rating = DTO.Rating;
        this.AgeRating = DTO.AgeRating;
        this.PosterPath = DTO.PosterPath;
        this.DurationMinutes = DTO.DurationMinutes;
        this.ReleaseDate = DTO.ReleaseDate;
    }

    static private  int? GetMovieAgeRatings(Movie movie)
    {
        // Get release dates which contain certifications
        if (movie.ReleaseDates == null) return null;

        var usReleases = movie.ReleaseDates.Results
            .FirstOrDefault(r => r.Iso_3166_1 == "US"  );

        var usRating = usReleases?.ReleaseDates
            .FirstOrDefault(rd => !string.IsNullOrEmpty(rd.Certification))?.Certification;

        if (usRating != null)
        {
            if (usRating == "G") return 0;
            else if (usRating == "PG") return 8;
            else if (usRating == "PG-13") return 13;
            else if (usRating == "R") return 17;
            else if(usRating =="NC-17") return 18;
            else return null;
        }
        else return null;
    }
    static public async Task<bool> AddNew(string ApiKey,long MovieID)
    {
        TMDbClient _Client = new TMDbClient(ApiKey);

        Movie movie = await _Client.GetMovieAsync((int)MovieID, MovieMethods.ReleaseDates);

        if (movie == null) return false;
        if(movie.ReleaseDate == null) return false;

        int? AgeRating = GetMovieAgeRatings(movie);
        


         if(IsMovieExists(movie.Id)) return false;
        else
        {
           
            MovieDTO dto = new MovieDTO();
            dto.MovieID = movie.Id;


            dto.Description = movie.Overview;
            dto.DurationMinutes = (short)movie.Runtime.Value;
            dto.Name = movie.Title;
            dto.Rating = movie.VoteAverage;
            dto.AgeRating = AgeRating;
            await _Client.GetConfigAsync();
            dto.PosterPath = _Client.GetImageUrl("w500",movie.PosterPath).ToString();
            dto.ReleaseDate = movie.ReleaseDate.Value;
            dto.Genras = movie.Genres.Select(genra => genra.Name).ToArray();
            return clsMovieData.Insert(dto);
        }
    }


    static public clsMovie Find(long MovieID)
    {
        clsMovieData.MovieDTO DTO = clsMovieData.Find(MovieID);

        if (DTO != null)
        {
            return new clsMovie(DTO);
        }
        else return null;
    }





    private clsMovie(MovieDTO DTO)
    {
        _Mode = enMode.Update;
        this.MovieID = DTO.MovieID;
        this.Name = DTO.Name;
        this.Description = DTO.Description;
        this.Rating = DTO.Rating;
        this.AgeRating = DTO.AgeRating;
        this.PosterPath = DTO.PosterPath;
        this.DurationMinutes = DTO.DurationMinutes;
        this.ReleaseDate = DTO.ReleaseDate;
        this.Genras = DTO.Genras;
    }

    static public Utility.ListContainer<MovieDTO> List(string MovieName,int Page = 1)
    {
        List<MovieDTO> Movies = clsMovieData.List(MovieName,Page);
        if (Movies == null) return null;
        ListContainer<MovieDTO> container = new ListContainer<MovieDTO>();
        container.Results = Movies;
        container.Page = (Page<=0)?1:Page;
        var Count = clsMovieData.GetNumberOfPagesAndResultFromList(MovieName);
        container.TotalResults = Count.Value.NumberOfResult;
        container.TotalPages = Count.Value.Pages;
        return container;

    }

    static public Utility.ListContainer<MovieDTO> ListCurrentPlayedMovies(int Page = 1)
    {
        List<MovieDTO> Movies = clsMovieData.ListNowPlayingMovies(Page);
        if (Movies == null) return null;
        ListContainer<MovieDTO> container = new ListContainer<MovieDTO>();
        container.Results = Movies;
        container.Page = (Page <= 0) ? 1 : Page;
        var Count = clsMovieData.GetNumberOfPagesAndResultFromListCurrentPlayingMovies();
        container.TotalResults = Count.Value.NumberOfResult;
        container.TotalPages = Count.Value.Pages;
        return container;

    }

    async static public Task<ListContainer<MovieDTO>> ListAsync(string MovieName, int Page = 1)
    {
        var task= clsMovieData.ListAsync(MovieName, Page);
        var Count = clsMovieData.GetNumberOfPagesAndResultFromList(MovieName);
        List<MovieDTO> Movies = await task;

        if (Movies == null) return null;
        ListContainer<MovieDTO> container = new ListContainer<MovieDTO>();
        container.Results = Movies;
        container.Page = (Page <= 0) ? 1 : Page;

        container.TotalResults = Count.Value.NumberOfResult;
        container.TotalPages = Count.Value.Pages;
        return container;
    }

    async static public Task<Utility.ListContainer<MovieDTO>> ListCurrentPlayedMoviesAsync(int Page = 1 , string MovieName = null,
        string Genra = null)
    {
        var task = clsMovieData.ListNowPlayingMoviesAsync(Page,MovieName,Genra);
        var Count = clsMovieData.GetNumberOfPagesAndResultFromListCurrentPlayingMovies(MovieName,Genra);
        List<MovieDTO> Movies = await task;

        if (Movies == null) return null;
        ListContainer<MovieDTO> container = new ListContainer<MovieDTO>();
        container.Results = Movies;
        container.Page = (Page <= 0) ? 1 : Page;

        container.TotalResults = Count.Value.NumberOfResult;
        container.TotalPages = Count.Value.Pages;
        return container;

    }


    public List<MovieShowTimeDTO> GetActiveMovieShowTimes()
    {
        if (_Mode == enMode.AddNew) return null;
        else return clsMovieShowTimeData.ListActiveMovieShowTimes(MovieID);
    }

    async public Task<List<MovieShowTimeDTO>> GetActiveMovieShowTimesAsync()
    {
        if (_Mode == enMode.AddNew) return null;
        else return await clsMovieShowTimeData.ListActiveMovieShowTimesAsync(MovieID);
    }


    static public bool IsNameUsedBefore(string Name)
    {
        return clsMovieData.IsNameUsedBefore(Name);
    }

    static public bool IsMovieExists(long MovieID)
    {
        return clsMovieData.IsMovieExists(MovieID);
    }

    
}

