using System.Net;
using System.IO.Compression;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Annytab.Fortnox.Middleware;
using Annytab.Fortnox.Options;
using Annytab.Fortnox.Services;
using Microsoft.AspNetCore.ResponseCompression;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Microsoft.AspNetCore.Identity;
using Annytab.Fortnox.Models;

// Create a builder
var builder = WebApplication.CreateBuilder(args);

// Add cache
builder.Services.AddDistributedMemoryCache();
if (builder.Configuration.GetSection("SiteOptions").GetSection("GeneralOptions")["RedisConnectionString"] != "") {
    builder.Services.AddStackExchangeRedisCache(options => {
        options.Configuration = builder.Configuration.GetSection("SiteOptions").GetSection("GeneralOptions")["RedisConnectionString"];
        options.InstanceName = "AnnytabFortnox:";
    });
}

// // Add cors
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AnyOrigin", builder => builder.AllowAnyOrigin());
// });

// Add the session service
builder.Services.AddSession(options => {

    // Set session options
    options.IdleTimeout = TimeSpan.FromMinutes(20d);
    options.Cookie.Name = ".AnnytabFortnox";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Add options
builder.Services.Configure<PasswordHasherOptions>(opt => opt.IterationCount = 600000);
builder.Services.Configure<MongoDatabaseOptions>(builder.Configuration.GetSection("MongoDatabaseOptions"));
builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection("SiteOptions"));

// Add Authentication
builder.Services.AddAuthentication()
.AddCookie("Administrator", options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.AccessDeniedPath = "/fel/401";
    options.LoginPath = "/admin/auth/login";
})
.AddCookie("Client", options =>
{
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.Cookie.MaxAge = TimeSpan.FromDays(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.AccessDeniedPath = "/fel/401";
    options.LoginPath = "/";
})
.AddScheme<AuthenticationSchemeOptions, ClientBasicAuthenticationMiddleware>("ClientApiAuthentication", null);

// Add http clients
builder.Services.AddHttpClient("Default", client =>
{
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AutomaticDecompression = DecompressionMethods.Brotli | DecompressionMethods.GZip | DecompressionMethods.Deflate });

// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal;
});

// Add Hsts
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromMinutes(5);
});

// Add controllers with views
builder.Services.AddControllersWithViews();

// Add services
builder.Services.AddSingleton<MongoService>();
builder.Services.AddSingleton<PasswordHasher<ClientModel>>();
builder.Services.AddSingleton<FortnoxService>();
builder.Services.AddSingleton<CommonService>();
builder.Services.AddSingleton<ClientService>();

// Build the application
var app = builder.Build();

// Use error handling
if (!app.Environment.IsDevelopment()) {

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseStatusCodePagesWithReExecute("/fel/{0}");
    app.UseHsts();
}
else {
    // Use when you want to debug in production
    app.UseDeveloperExceptionPage();
}

// Register serializers for MongoDB
BsonSerializer.RegisterSerializer(typeof(decimal), new DecimalSerializer(BsonType.Decimal128));
BsonSerializer.RegisterSerializer(typeof(decimal?), new NullableSerializer<decimal>(new DecimalSerializer(BsonType.Decimal128)));

// Use static files
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Cache static files for 365 days
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=25920000");
    }
});

// Use sessions
app.UseSession();

// Use routing
app.UseRouting();

// Use CORS
//app.UseCors();

// Use authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Use response compression
if (!app.Environment.IsDevelopment()) {
    app.UseResponseCompression();
}

// Add controller attribute routing
app.MapControllers();

// Start the application
app.Run();
