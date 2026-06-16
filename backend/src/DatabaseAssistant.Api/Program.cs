using DatabaseAssistant.Application.Agents;
using DatabaseAssistant.Application.Services;
using DatabaseAssistant.Application.Tools;
using DatabaseAssistant.Domain.Interfaces;
using DatabaseAssistant.Infrastructure.Database;
using DatabaseAssistant.Infrastructure.Repositories;
using DatabaseAssistant.Api.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{RequestId}] [{ConversationId}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient("anthropic");

// CORS
builder.Services.AddCors(o => o.AddPolicy("Angular", p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

// JWT (dev: accept any token signed with dev key)
var devKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("dev-secret-key-minimum-32-chars-long-for-hmac"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = devKey
        };
    });
builder.Services.AddAuthorization();

// EF Core — read-only enterprise DB
builder.Services.AddDbContext<EnterpriseReadDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("ReadOnlyConnection"),
        sql => sql.CommandTimeout(30)));

// EF Core — conversation memory DB
builder.Services.AddDbContext<ConversationDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("AppConnection")));

// Domain + Application services
builder.Services.Configure<FieldAccessPoliciesConfig>(
    builder.Configuration.GetSection("FieldAccessPolicies"));
builder.Services.Configure<AnthropicSettings>(
    builder.Configuration.GetSection("Anthropic"));

var anthropicApiKey = builder.Configuration["Anthropic:ApiKey"];
if (string.IsNullOrWhiteSpace(anthropicApiKey))
{
    Log.Warning("Anthropic:ApiKey is not set — using MockClaudeClient (real DB, keyword-based routing)");
    builder.Services.AddScoped<IClaudeClient, MockClaudeClient>();
}
else
{
    builder.Services.AddScoped<IClaudeClient, RealClaudeClient>();
}

builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ConversationService>();
builder.Services.AddScoped<AgentService>();
builder.Services.AddHostedService<ConversationExpiryService>();

// Tool registry — order matters for display, all IAiTool impls auto-discovered
builder.Services.AddScoped<IAiTool, CustomerSearchTool>();
builder.Services.AddScoped<IAiTool, CustomerCountTool>();
builder.Services.AddScoped<IAiTool, OrderSearchTool>();
builder.Services.AddScoped<IAiTool, OrderCountTool>();
builder.Services.AddScoped<ToolRegistry>();

var app = builder.Build();

// Auto-migrate conversation tables at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ConversationDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
