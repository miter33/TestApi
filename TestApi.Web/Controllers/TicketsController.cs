using Microsoft.AspNetCore.Mvc;
using TestApi.Web.DTOs;
using TestApi.Web.Models;
using TestApi.Web.Services;

namespace TestApi.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController(ITicketService ticketService) : ControllerBase
    {
        /// <summary>
        /// Gets all tickets
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<Ticket>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<Ticket>>> GetTickets([FromQuery] FilterRequestModel filter, CancellationToken cancellationToken)
        {
            var tickets = await ticketService.GetTicketsAsync(filter, cancellationToken);
            return Ok(tickets);
        }

        /// <summary>
        /// Get ticket by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Ticket), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<Ticket>>> GetTicketById(int id, CancellationToken cancellationToken)
        {
            var ticket = await ticketService.GetTicketByIdAsync(id, cancellationToken);
            return ticket is null ? NotFound() : Ok(ticket);
        }
    }
}
