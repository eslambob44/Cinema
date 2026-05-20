namespace CinemaApi.Options
{
    public class PaypalOptions
    {
        public string ClientID { get; set; }
        public string ClientSecret { get; set; }
        public string ReturnURL { get; set; }
        public string CancelURL { get; set; }
    }
}
