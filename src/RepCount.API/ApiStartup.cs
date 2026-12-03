using Microsoft.EntityFrameworkCore;
using RepCount.Application.Users;
using RepCount.Domain.Users;
using RepCount.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<RepCountDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("RepCount")
        ?? throw new InvalidOperationException(
            "ConnectionStrings:RepCount must be configured.");

    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IUserProfileRepository, EfUserProfileRepository>();
builder.Services.AddScoped<CreateUserProfile>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepCountDbContext>();
    var createProfile = scope.ServiceProvider.GetRequiredService<CreateUserProfile>();

    await using var transaction = await db.Database.BeginTransactionAsync();

    var identityId = $"phase4-check-{Guid.NewGuid():N}";

    var first = await createProfile.ExecuteAsync(
        identityId, "Phase 4 Test", FitnessFocus.DeskJobWellness);

    var duplicate = await createProfile.ExecuteAsync(
        identityId, "Duplicate Test", FitnessFocus.DeskJobWellness);

    var stored = await db.UserProfiles.AsNoTracking()
        .SingleAsync(profile => profile.IdentityUserId == identityId);

    if (first is null || duplicate is not null ||
        stored.Id != first.Id || stored.DisplayName != "Phase 4 Test")
    {
        throw new InvalidOperationException("Profile persistence check failed.");
    }

    await transaction.RollbackAsync();
    app.Logger.LogInformation("Profile persistence check passed.");
}

app.Run();
