using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI registrations
builder.Services.AddSingleton<ITokenValidator, TokenValidator>();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Exception handling middleware FIRST
app.UseExceptionHandlingMiddleware();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Authentication NEXT
app.UseAuthenticationMiddleware();

// Logging LAST (wraps the remaining pipeline)
app.UseRequestResponseLogging();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
