using FluentValidation;
using UserManagementAPI.Repositories;
using UserManagementAPI.Services;
using UserManagementAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "User Management API", Version = "v1" });
});

// Add FluentValidation for input validation
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserDtoValidator>();

// Add repositories
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

// Add services
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
