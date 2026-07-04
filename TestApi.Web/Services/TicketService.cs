using Microsoft.EntityFrameworkCore;
using TestApi.Web.Data;
using TestApi.Web.DTOs;
using TestApi.Web.Exceptions;
using TestApi.Web.Models;
using TestApi.Web.Options;

namespace TestApi.Web.Services
{
    public class TicketService(IHttpClientFactory httpClientFactory, TicketsDbContext dbContext) : ITicketService
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient(TicketsApiOptions.HttpClientName);

        public async Task<IReadOnlyList<Ticket>> GetTicketsAsync(FilterRequestModel filter, CancellationToken cancellationToken)
        {
            try
            {
                var posts = await _httpClient.GetFromJsonAsync<List<JsonPlaceholderPost>>($"posts?_page={filter.Page}&_limit={filter.Limit}", cancellationToken);

                var tickets = posts?.Select(MapToTicket).ToList() ?? [];

                foreach (var ticket in tickets)
                {
                    await UpsertCacheAsync(ticket, cancellationToken);
                }

                return tickets;
            }
            catch (Exception ex)
            {
                throw new TicketsApiException("Failed to retrieve tickets from the third-party tickets api.", StatusCodes.Status502BadGateway, "SomeTitle", ex);
            }
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync($"posts/{id}", cancellationToken);
            }
            catch (Exception ex)
            {
                throw new TicketsApiException($"Failed to retrieve ticket by {id} from the third-party tickets api.", StatusCodes.Status502BadGateway, "SomeTitle", ex);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new TicketsApiException($"Third-party tickets API returned status {(int)response.StatusCode} for ticket {id}.", StatusCodes.Status502BadGateway, "SomeTitle");
            }

            var post = await response.Content.ReadFromJsonAsync<JsonPlaceholderPost>(cancellationToken);
            return post is not null ? MapToTicket(post) : null;
        }

        public async Task<IReadOnlyList<Ticket>> GetCachedTicketsAsync(CancellationToken cancellationToken)
        {
            var entities = await dbContext.Tickets
                .AsNoTracking()
                .ToListAsync();

            return entities.Select(_ => new Ticket(_.Id, _.ReporterId, _.Subject, _.Description)).ToList();
        }

        private async Task UpsertCacheAsync(Ticket ticket, CancellationToken cancellationToken)
        {
            var existing = await dbContext.Tickets.FindAsync([ticket.Id], cancellationToken);

            if (existing is null)
            {
                await dbContext.Tickets.AddAsync(new TicketEntity
                {
                    Id = ticket.Id,
                    ReporterId = ticket.ReporterId,
                    Subject = ticket.Subject,
                    Description = ticket.Description,
                    CachedAtUtc = DateTime.UtcNow
                }, cancellationToken);
            }
            else
            {
                existing.ReporterId = ticket.ReporterId;
                existing.Subject = ticket.Subject;
                existing.Description = ticket.Description;
                existing.CachedAtUtc = DateTime.UtcNow;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static Ticket MapToTicket(JsonPlaceholderPost post)
        {
            return new(post.Id, post.UserId, post.Title, post.Body);
        }
    }
}
