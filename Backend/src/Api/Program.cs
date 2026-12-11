using System.Reflection;
using System.Text;

using Api.Filters;
using DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var validationParams = new TokenValidationParameters
{
    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
    ValidIssuer = builder.Configuration["Jwt:Issuer"],
    ValidAudience = builder.Configuration["Jwt:Audience"],
    ClockSkew = TimeSpan.Zero,
};

builder.Services.AddAuthentication("default");
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ExceptionFilter>();
    });

builder.Services.AddScoped<AuthenticationFilter>(provider =>
{
    return new AuthenticationFilter(validationParams);
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCustomServices(builder.Configuration);

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Parque Temático Virtual API",
        Description = "API para gestionar todas las operaciones del parque temático."
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

var myAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = string.Empty;
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Parque Temático API v1");
    });
}

app.MapControllers();

app.UseAuthentication();

app.UseCors(myAllowSpecificOrigins);

app.ApplyDatabaseMigrations();

app.Run();
