using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TestApi.Web.Data;
using TestApi.Web.ErrorHandling;
using TestApi.Web.Options;
using TestApi.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<TicketsApiOptions>(builder.Configuration.GetSection(TicketsApiOptions.SectionName));

builder.Services.AddHttpClient(TicketsApiOptions.HttpClientName, (serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<TicketsApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
})
.AddStandardResilienceHandler();

builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddDbContext<TicketsDbContext>(opt => opt.UseInMemoryDatabase("TicketCache"));

builder.Services.AddExceptionHandler<TicketsExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
