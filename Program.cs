using Auth.API.Data;
using Auth.API.Entities;
using Auth.API.Extensions;
using Auth.API.Middlewares;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddAuthentication();
    
    builder.Services.AddControllers();
    
    builder.Services.AddSwaggerConfiguration();

    builder.Services.AddEndpointsApiExplorer();
    
    builder.Services.AddScopesConfiguration();
    

    builder.Services.AddIdentityApiEndpoints<User>()
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDBContext>();
    
    builder.Services.AddOpenApiDocument();

    builder.Services.AddDbContext<ApplicationDBContext>(options =>
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    });

    var app = builder.Build();

    app.UseMiddlewarsConfiguration();


// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseOpenApi();
        app.UseSwaggerUi();
    }

    app.UseHttpsRedirection();

    app.MapGroup("api/identity")
        .WithTags("Identity")
        .MapIdentityApi<User>();
        
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"{ex} Application startup failed");
}
