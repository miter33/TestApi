using TestApi.Web.DTOs;
using TestApi.Web.Models;

namespace TestApi.Web.Services
{
    public interface ITicketService
    {
        Task<IReadOnlyList<Ticket>> GetTicketsAsync(FilterRequestModel filter, CancellationToken cancellationToken);
        Task<Ticket?> GetTicketByIdAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Ticket>> GetCachedTicketsAsync(CancellationToken cancellationToken);
    }
}
