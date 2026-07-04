namespace TestApi.Web.Data
{
    public class TicketEntity
    {
        public int Id { get; set; }
        public int ReporterId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CachedAtUtc { get; set; }
    }
}
