using System.Security.Claims;
using System.Text;
using CrescentSchool.BLL.Extensions;
using CrescentSchool.BLL.Interfaces;
using CrescentSchool.BLL.Services;
using CrescentSchool.BLL.Validation;
using CrescentSchool.Core.Enums.Jobs;
using CrescentSchool.Core.ExceptionHandling;
using CrescentSchool.Core.Extensions;
using CrescentSchool.Core.Options;
using CrescentSchool.DAL.DbContext;
using CrescentSchool.DAL.Entities;
using CrescentSchool.DAL.Repositories;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace CrescentSchool.Host;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddHangfire();

        var jwtSettingsSection = builder.Configuration.GetSection("Jwt");

        var loggingConfiguration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(loggingConfiguration)
            .CreateLogger();

        builder.Host.UseSerilog();

        // Database Configuration
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        );

        // Identity Configuration
        // Must be registered before JWT authentication
        builder
            .Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // JWT Authentication Configuration
        builder
            .Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettingsSection["Issuer"],
                    ValidAudience = jwtSettingsSection["Audience"],

                    RoleClaimType = ClaimTypes.Role,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettingsSection["Key"]!)
                    ),
                };
            });

        builder.Services.AddAuthorization();

        // Options Configuration
        builder.Services.BindOptions<UpcommingSessionsOptions>("UpcommingSessionsOptions");

        builder.Services.BindOptions<ZoomOptions>("ZoomOptions");

        // Services and Repositories
        builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

        builder.Services.AddScoped<IInstructorService, InstructorService>();
        builder.Services.AddScoped<IInstructorsRepository, InstructorsRepository>();

        builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();
        builder.Services.AddScoped<IStudentService, StudentsService>();

        builder.Services.AddScoped<IParentsRepository, ParentsRepository>();
        builder.Services.AddScoped<IParentService, ParentService>();

        builder.Services.AddScoped<ISessionsRepository, SessionsRepository>();
        builder.Services.AddScoped<ISessionService, SessionService>();

        builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

        // Validators
        builder.Services.AddScoped<RescheduleSessionValidator>();
        builder.Services.AddScoped<CancelSessionValidator>();

        // Zoom Integration
        builder.Services.AddHttpClient<IZoomService, ZoomService>();

        builder.Services.AddScoped<IZoomWebhookInboxRepository, ZoomWebhookInboxRepository>();

        builder.Services.AddScoped<IZoomWebhookInbox, ZoomWebhookInbox>();

        // Exception Handling Middleware
        builder.Services.AddTransient<ExceptionHandlingMiddleware>();

        // Controllers and Swagger
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // CORS Configuration
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                if (builder.Environment.IsDevelopment())
                {
                    policy.AllowAnyOrigin();
                }
                else
                {
                    policy.WithOrigins(
                        "https://crescentschoolacademy.com",
                        "https://www.crescentschoolacademy.com"
                    );
                }

                policy.AllowAnyHeader().AllowAnyMethod();
            });
        });

        var app = builder.Build();

        // Exception Handling
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Request Logging
        app.UseSerilogRequestLogging();

        // Routing
        app.UseRouting();

        // CORS must run before authentication and authorization
        app.UseCors();

        // Hangfire Jobs
        await app.AddHangfireJobsAsync(builder.Configuration);

        // Hangfire Dashboard
        app.UseHangfireDashboard(
            "/hangfire",
            new DashboardOptions { Authorization = [new HangfireDashboardAuthorizationFilter()] }
        );

        // Seed Identity Roles and Users
        // using (var scope = app.Services.CreateScope())
        // {
        //     await IdentitySeeder.SeedRolesAndUsersAsync(
        //         scope.ServiceProvider
        //     );
        // }

        // Swagger
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // HTTPS Redirection
        app.UseHttpsRedirection();

        // Authentication and Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Health Check Endpoint
        app.MapGet("/health", () => Results.Ok("OK")).AllowAnonymous();

        // Controllers
        app.MapControllers();

        await app.RunAsync();
    }
}
