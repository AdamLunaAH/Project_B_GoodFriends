using Services;
using Configuration.Extensions;
using DbContext.Extensions;
using DbRepos;
using Encryption.Extensions;
using Services.Interfaces;
using Models.Interfaces;
using Models.Authorization;

using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);


// MVC instead of Razor Pages

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// Configuration and secrets
builder.Configuration.AddSecrets(builder.Environment);

// Encryption and database
builder.Services.AddEncryptions(builder.Configuration);
builder.Services.AddDatabaseConnections(builder.Configuration);
builder.Services.AddUserBasedDbContext();

// Version and environment info
builder.Services.AddVersionInfo();
builder.Services.AddEnvironmentInfo();

// Add IdentityServices to DbContext.MainDbContext
builder.Services.AddDefaultIdentity<User>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = true;
}).AddEntityFrameworkStores<DbContext.MainDbContext>();

// Configure cookie authentication to redirect to AccountController Login action
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Allow both HTTP and HTTPS in development
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Name = "FriendsAuth";
});


#region HttpClient
builder.Services.AddHttpClient("FriendsWebApi", options =>
{
    options.BaseAddress = new Uri(builder.Configuration["DataService:WebApiBaseUri"]);
    options.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json", 1.0));
});
#endregion
//Model Authorization
builder.Services.AddSingleton<IAuthorizationHandler, FriendsAuthorizationHandler>();

//Used for Identity email verification
builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, EmailService>();

#region Repositories
builder.Services.AddScoped<AdminDbRepos>();
builder.Services.AddScoped<AddressesDbRepos>();
builder.Services.AddScoped<FriendsDbRepos>();
builder.Services.AddScoped<LoginDbRepos>();
builder.Services.AddScoped<PetsDbRepos>();
builder.Services.AddScoped<QuotesDbRepos>();
#endregion

#region Active datasource selector
builder.Services.AddSingleton<IFriendsServiceActive, FriendsServiceActive>();

builder.Services.AddScoped<IAdminService>(sp =>
    sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<AdminServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<AdminServiceDb>(sp),
    });

builder.Services.AddScoped<IFriendsService>(sp =>
    sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<FriendsServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<FriendsServiceDb>(sp),
    });

builder.Services.AddScoped<IAddressesService>(sp =>
    sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<AddressesServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<AddressesServiceDb>(sp),
    });

builder.Services.AddScoped<IPetsService>(sp =>
    sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<PetsServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<PetsServiceDb>(sp),
    });

builder.Services.AddScoped<IQuotesService>(sp =>
    sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<QuotesServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<QuotesServiceDb>(sp),
    });
#endregion

var app = builder.Build();

// Error handling
app.Use(async (context, next) =>
{
    try
    {
        await next.Invoke();

        // Handle 404 status
        if (context.Response.StatusCode == 404)
        {
            context.Request.Path = "/Home/Error";
            await next.Invoke();
        }
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An unhandled exception occurred.");

        context.Response.StatusCode = 500;
        context.Request.Path = "/Home/Error";

        try
        {
            await next.Invoke();
        }
        catch
        {
            // If error page fails, return plain text
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync("An error occurred while processing your request. Please try again later.");
        }
    }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Optional test endpoint
app.MapGet("/hello", () =>
{
    var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    var envMyOwn = Environment.GetEnvironmentVariable("MyOwn");

    return $"Hello World!\nASPNETCORE_ENVIRONMENT: {env}\nMyOwn: {envMyOwn}";
});

app.Run();
