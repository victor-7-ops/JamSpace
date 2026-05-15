using Microsoft.EntityFrameworkCore;
using JamSpace.Shared.Data;
using JamSpace.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<JamSpaceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Services
builder.Services.AddScoped<IBookingService, BookingService>();

var app = builder.Build();

// Seed test data if empty
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<JamSpace.Shared.Data.JamSpaceDbContext>();
    context.Database.EnsureCreated();

    if (!context.Users.Any())
    {
        context.Users.Add(new JamSpace.Shared.Models.User { Username = "admin", PasswordHash = "admin", Role = JamSpace.Shared.Models.RoleEnum.Staff });
        context.SaveChanges();
    }

    if (!context.Bands.Any())
    {
        context.Bands.Add(new JamSpace.Shared.Models.Band { BandName = "Default Band", ContactPerson = "Admin", UserId = 1 });
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
