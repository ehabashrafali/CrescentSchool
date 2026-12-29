using System.Security.Claims;
using System.Text;
using CrescentSchool.API.DataSeed;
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

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        );

        builder.Services.BindOptions<UpcommingSessionsOptions>("UpcommingSessionsOptions");

        builder.Services.BindOptions<ZoomOptions>("ZoomOptions");

        builder.Host.UseSerilog();

        builder
            .Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
        builder.Services.AddScoped<IInstructorService, InstructorService>();
        builder.Services.AddScoped<IInstructorsRepository, InstructorsRepository>();
        builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();
        builder.Services.AddScoped<IParentsRepository, ParentsRepository>();
        builder.Services.AddScoped<IParentService, ParentService>();
        builder.Services.AddScoped<IStudentService, StudentsService>();
        builder.Services.AddScoped<ISessionsRepository, SessionsRepository>();
        builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
        builder.Services.AddScoped<RescheduleSessionValidator>();
        builder.Services.AddScoped<CancelSessionValidator>();
        builder.Services.AddScoped<ISessionService, SessionService>();
        builder.Services.AddHttpClient<IZoomService, ZoomService>();
        builder.Services.AddScoped<IZoomWebhookInboxRepository, ZoomWebhookInboxRepository>();
        builder.Services.AddScoped<IZoomWebhookInbox, ZoomWebhookInbox>();

        // Register Exception Handling Middleware
        builder.Services.AddTransient<ExceptionHandlingMiddleware>();

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            });
        });

        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseSerilogRequestLogging();
        app.UseCors();

        await app.AddHangfireJobsAsync(builder.Configuration);

        app.UseHangfireDashboard(
            "/hangfire",
            new DashboardOptions { Authorization = [new HangfireDashboardAuthorizationFilter()] }
        );

        // using (var scope = app.Services.CreateScope())
        // {
        //     await IdentitySeeder.SeedRolesAndUsersAsync(scope.ServiceProvider);
        // }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.MapGet("/health", () => Results.Ok("OK")).AllowAnonymous();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
