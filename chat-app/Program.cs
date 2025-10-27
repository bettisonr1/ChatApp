using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using chat_app_c.data;
using chat_app_c.service;
using chat_app_c.service.security;
using chat_app_c.websocket;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace chat_app_c;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContextFactory<AppDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("Database"));
        });

        builder.Services.AddOpenTelemetry()
            // configure the name of our service that is generating all of the telemetry data... 
            // important in cases where we have many services sending telemetry data to a single destination
            .ConfigureResource(resource => resource.AddService("ChatApp"))
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();

                metrics.AddOtlpExporter();
            })
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();

                tracing.AddOtlpExporter();
            });

        builder.Logging.AddOpenTelemetry(logging => logging.AddOtlpExporter());

        builder.Services.AddScoped(p =>
            p.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
                ValidAudience = builder.Configuration["JwtConfig:Audience"],
                // this key should be stored somewhere secure... like AWS Serets... the added advantage of using something like
                // Secrets Manager is that we can rotate the key without having to redeploy
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtConfig:Key"]!)),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true
            };
        });
        builder.Services.AddAuthorization();

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
                options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
            });

        builder.Services.AddScoped<IMessageService, MessageService>();
        builder.Services.AddScoped<IGroupService, GroupService>();
        builder.Services.AddSingleton<WebSocketConnectionManager>();
        builder.Services.AddScoped<SubscriptionService, SubscriptionService>();
        builder.Services.AddScoped<WebSocketHandler, WebSocketHandler>();
        builder.Services.AddScoped<RequestValidator, RequestValidator>();
        builder.Services.AddScoped<IAuthService, JwtService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
        // builder.Services.AddScoped<Server, Server>();


        var app = builder.Build();


        if(app.Environment.IsDevelopment())
        {
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate(); // Applies any pending migrations
            }
        }
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.UseWebSockets();
        app.Map("/ws", async context =>
        {
            using var scope = app.Services.CreateScope();

            if (context.WebSockets.IsWebSocketRequest
                    && scope.ServiceProvider.GetRequiredService<RequestValidator>().Validate(context))
            {
                var userId = int.Parse(context.Request.Headers["UserId"].ToString());
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                await scope.ServiceProvider.GetRequiredService<WebSocketHandler>().HandleAsync(userId, webSocket);
            }
            else
            {
                context.Response.StatusCode = 400;
            }
        });

        app.Run();

    }
}