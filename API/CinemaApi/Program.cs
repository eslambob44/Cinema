
using CinamaDataAccessLayer;
using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinamaDataAccessLayer.Stores;
using CinemaApi;
using CinemaApi.Authorization;
using CinemaApi.Options;
using CinemaApi.Seads;
using CinemaBusinessLayer;
using CinemaBusinessLayer.Services;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllers().AddNewtonsoftJson();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // This uses the fully qualified name (Namespace.Type) to avoid collisions
    options.CustomSchemaIds(type => type.FullName);
});
builder.Services.AddDbContext<ApplicationDbContext>
    (op => op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));
builder.Services.AddIdentityCore<Customer>
    (
    o =>
    {
        o.User.RequireUniqueEmail = true;
        o.SignIn.RequireConfirmedEmail = true;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = true;
        o.Password.RequireUppercase = true;
    }
    ).AddDefaultTokenProviders();

builder.Services.AddHangfire((configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnectionString"))));

builder.Services.AddHangfireServer();
AppConfig.Init(builder.Configuration);


builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<JWTOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<TMBDOptions>(builder.Configuration.GetSection("TMBD"));
builder.Services.Configure<MainAdminOption>(builder.Configuration.GetSection("MainAdmin"));
builder.Services.Configure<PaypalOptions>(builder.Configuration.GetSection("Paypal"));

builder.Services.AddScoped<IUserStore<Customer>, UesrEmailStore>();
builder.Services.AddScoped<IUserEmailStore<Customer>, UesrEmailStore>();
builder.Services.AddScoped<IEmailSender,MailKitEmailSender>();
builder.Services.AddScoped<CustomerRefreshTokenData>();
builder.Services.AddScoped<ICustomerTokenService,CustomerJwtTokenService>();

builder.Services.AddScoped<IUserTokenService,UserJwtTokenService>();
builder.Services.AddScoped<RefreshTokenService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SignInManager<Customer>>();
builder.Services.AddScoped<clsMovieWithContextData>();
builder.Services.AddScoped<clsMovieRepo>();
builder.Services.AddScoped<clsMovieBookingData>();
builder.Services.AddScoped<clsMovieBooking>();
builder.Services.AddScoped<IPaymentService,clsPaypal>();
builder.Services.AddScoped<clsPaymentData>();
builder.Services.AddScoped<IAuthorizationHandler, MovieBookingOwnedByCustomerHandler>();
builder.Services.AddScoped<ISeeder, SeatTypeSeeder>();
builder.Services.AddScoped<ISeeder, SeatsSeeder>();
builder.Services.AddScoped<ISeeder, RoleSeeder>();
builder.Services.AddScoped<ISeeder, AdminSeeder>();
builder.Services.AddScoped<ISeeder, DiscountTypeSeeder>();
builder.Services.AddScoped<ApplicationSeeder>();

builder.Services.AddRateLimiter(options =>
{

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync("Too many request. please try again later", cancellationToken);
    };

    options.AddPolicy("AuthLimiter", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: ip,
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = int.Parse(builder.Configuration.GetSection("RateLimit:AuthLimit:PermitLimit").Value),
                Window = TimeSpan.FromMinutes(int.Parse(builder.Configuration.GetSection("RateLimit:AuthLimit:Minutes").Value)),
                QueueLimit = 0,
                SegmentsPerWindow = int.Parse(builder.Configuration.GetSection("RateLimit:AuthLimit:Windows").Value)
            });
    });

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = int.Parse(builder.Configuration.GetSection("RateLimit:GlobalLimit:PermitLimit").Value),
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(int.Parse(builder.Configuration.GetSection("RateLimit:GlobalLimit:Minutes").Value))
            }));
});

//builder.Services.AddControllers().AddNewtonsoftJson();

// Add JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey
            (System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero
    };
});


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("IsActive", policy =>
        policy.RequireAssertion(context=>
        {
            bool IsActive = true;
            if(bool.TryParse(context.User.Claims.FirstOrDefault(claim=>claim.Type == "IsActive")?.Value?.ToString(), out bool Temp))
            {
                IsActive = Temp;
            }
            return true;
        }

        )   
    );
    options.AddPolicy("MovieBookingOwnedByCustomer", policy =>
        policy.Requirements.Add(new MovieBookingOwnedByCustomerRequirement()));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRateLimiter();


app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var seeder = scope.ServiceProvider.GetRequiredService<ApplicationSeeder>();
    await seeder.SeedAllAsync(db, scope.ServiceProvider);
}


app.Run();


