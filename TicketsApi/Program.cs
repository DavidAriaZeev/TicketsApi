using FluentValidation;
using TicketsApi.Application.Validators;
using TicketsApi.Presentation.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// DI – Repositories
builder.Services.AddSingleton<ITicketRepository, TicketRepository>(); // singlton for save memory

// DI – Services
builder.Services.AddScoped<ITicketService, TicketService>();

// Validation
builder.Services.AddScoped<IValidator<CreateTicketRequest>, CreateTicketRequestValidator>();

var app = builder.Build();

// Middleware
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

// Endpoints
app.MapTickets();

app.Run();
