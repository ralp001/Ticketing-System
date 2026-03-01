using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using Ticketing.Infrastructure;
using Ticketing.Infrastructure.Data;
using StackExchange.Redis;
using Ticketing.Infrastructure.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

// --- STEP 1: LOAD ENVIRONMENT VARIABLES ---
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();

// --- STEP 2: REDIS INITIALIZATION ---
var rawRedisUrl = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
string redisUrl;
if (!string.IsNullOrEmpty(rawRedisUrl) && rawRedisUrl.StartsWith("redis://"))
{
    var uri = new Uri(rawRedisUrl);
    var password = uri.UserInfo.Split(':').LastOrDefault();
    redisUrl = $"{uri.Host}:{uri.Port},password={password},abortConnect=false";
}
else
{
    redisUrl = rawRedisUrl ?? "34.70.122.249:6379,abortConnect=false";
}

try
{
    var multiplexer = ConnectionMultiplexer.Connect(redisUrl);
    builder.Services.AddSingleton<IConnectionMultiplexer>(multiplexer);
    Console.WriteLine("✅ Redis IConnectionMultiplexer initialized for Ticketing.");
}
catch (Exception ex)
{
    Console.WriteLine($"🛑 Redis Connection Error: {ex.Message}");
}

// --- STEP 3: CORE SERVICES ---
builder.Services.AddControllers().AddJsonOptions(opt =>
    opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();

// --- STEP 4: INFRASTRUCTURE & MEDIATR ---
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Ticketing.Application.Commands.Tickets.CreateTicket.CreateTicketCommand).Assembly);
    // Added this to ensure Infrastructure handlers are found (matching Product API logic)
    cfg.RegisterServicesFromAssembly(typeof(InfrastructureDependencyInjection).Assembly);
});

// --- STEP 5: SWAGGER CONFIGURATION ---
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Emutare Ticketing & Support API", Version = "v1" });

    c.TagActionsBy(api => {
        var tag = api.ActionDescriptor.EndpointMetadata.OfType<TagsAttribute>().FirstOrDefault();
        return new[] { tag?.Tags[0] ?? "Miscellaneous" };
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});

// --- STEP 6: AUTHENTICATION ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        var jwtKey = builder.Configuration["JWT_SECRET_KEY"];
        if (string.IsNullOrEmpty(jwtKey)) throw new Exception("🛑 JWT_SECRET_KEY is missing!");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "Emutare Auth",
            ValidAudience = "http://localhost:8000",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

var app = builder.Build();

// --- STEP 7: AUTOMATIC MIGRATIONS ---
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();
        context.Database.Migrate();
        Console.WriteLine("✅ Ticketing database migration applied successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"🛑 Migration Error: {ex.Message}");
    }
}

// --- STEP 8: PIPELINE ORDER ---
app.UsePathBase("/ticketing");

// Ensure Swagger is outside the path base logic to avoid double-prefixing
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        // Points to the JSON file relative to the PathBase
        c.SwaggerEndpoint("/ticketing/swagger/v1/swagger.json", "Ticketing API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();