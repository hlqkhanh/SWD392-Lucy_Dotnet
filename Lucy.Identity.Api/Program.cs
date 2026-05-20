using Lucy.Identity.Api.Authentication;
using Lucy.Identity.Api.Identity;
using Lucy.Identity.Api.Storage;
using Microsoft.AspNetCore.DataProtection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys")));
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<FileUserStoreOptions>(builder.Configuration.GetSection(FileUserStoreOptions.SectionName));
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<IUserRepository, FileUserRepository>();
builder.Services.AddScoped<IdentityService>();
builder.Services
    .AddAuthentication(JwtAuthenticationDefaults.AuthenticationScheme)
    .AddScheme<JwtAuthenticationOptions, JwtAuthenticationHandler>(
        JwtAuthenticationDefaults.AuthenticationScheme,
        options => { });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
