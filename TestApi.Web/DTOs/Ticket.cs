namespace TestApi.Web.DTOs
{
    public sealed record Ticket(int Id, int ReporterId, string Subject, string Description);
}
