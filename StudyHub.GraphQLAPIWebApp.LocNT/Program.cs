using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudyHub.GraphQLAPIWebApp.LocNT.Auth;
using StudyHub.GraphQLAPIWebApp.LocNT.GraphQL;
using StudyHub.Repositories.LocNT;
using StudyHub.Repositories.LocNT.DBContext;
using StudyHub.Services.LocNT;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ─── 1. DbContext ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<StudyHubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ─── 2. Dependency Injection — Repositories & Services ───────────────────────
builder.Services.AddScoped<IAnnouncementLocNtRepository, AnnouncementLocNtRepository>();
builder.Services.AddScoped<IAnnouncementLocNtService, AnnouncementLocNtService>();
builder.Services.AddScoped<IAuthLocNtService, AuthLocNtService>();

// ─── 3. IHttpContextAccessor (dùng trong Mutations để lấy userId từ JWT) ──────
builder.Services.AddHttpContextAccessor();

// ─── 4. JWT Authentication ────────────────────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

// ─── 5. GraphQL Server (HotChocolate) ─────────────────────────────────────────
builder.Services
    .AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Queries>()
    .AddMutationType<Mutations>()
    .AddTypeExtension<AuthMutation>()   // Extend Mutations với Login / Register
    .AddFiltering()
    .AddSorting()
    .BindRuntimeType<DateTime, DateTimeType>()
    .ModifyRequestOptions(opt => opt.IncludeExceptionDetails = builder.Environment.IsDevelopment());

var app = builder.Build();

// ─── 6. Middleware Pipeline ───────────────────────────────────────────────────
app.UseHttpsRedirection();

app.UseAuthentication(); // ← PHẢI trước UseAuthorization
app.UseAuthorization();

// ─── 7. GraphQL Endpoint (Banana Cake Pop IDE tại /graphql) ──────────────────
app.MapGraphQL();

app.Run();
