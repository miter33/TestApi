using Microsoft.EntityFrameworkCore;

namespace TestApi.Web.Data
{
    public class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DbContext(options)
    {
        public DbSet<TicketEntity> Tickets => Set<TicketEntity>();
    }
}
