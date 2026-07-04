namespace TestApi.Web.Options
{
    public class TicketsApiOptions
    {
        public const string SectionName = "TicketsApi";
        public const string HttpClientName = "TicketsApi";
        public required string BaseUrl { get; set; }
    }
}
