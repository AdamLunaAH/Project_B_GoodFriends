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

// Add services to the container.
builder.Services.AddRazorPages(option =>
{
    option.Conventions.AuthorizeFolder("/Members");
}).AddRazorRuntimeCompilation();

//adding support for several secret sources and database sources
//to use either user secrets or azure key vault depending on UseAzureKeyVault tag in appsettings.json
builder.Configuration.AddSecrets(builder.Environment);

//use encryption and multiple Database connections and their respective DbContexts
builder.Services.AddEncryptions(builder.Configuration);
builder.Services.AddDatabaseConnections(builder.Configuration);
builder.Services.AddUserBasedDbContext();

// adding version and environment info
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
    options.Cookie.Name = "FriendAuth";
});

#region Injecting a dependency service to read FriendsWebApi
builder.Services.AddHttpClient(name: "FriendsWebApi", configureClient: options =>
{
    options.BaseAddress = new Uri(builder.Configuration["DataService:WebApiBaseUri"]);
    options.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
            mediaType: "application/json",
            quality: 1.0));
});

// Model Authorization
builder.Services.AddSingleton<IAuthorizationHandler, FriendsAuthorizationHandler>();

//Used for Identity email verification
builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, EmailService>();

//Inject DbRepos and Services
builder.Services.AddScoped<AdminDbRepos>();
builder.Services.AddScoped<AddressesDbRepos>();
builder.Services.AddScoped<FriendsDbRepos>();
builder.Services.AddScoped<LoginDbRepos>();
builder.Services.AddScoped<PetsDbRepos>();
builder.Services.AddScoped<QuotesDbRepos>();



builder.Services.AddSingleton<IFriendsServiceActive, FriendsServiceActive>();

// builder.Services.AddScoped<IAdminService, AdminServiceDb>();
// builder.Services.AddScoped<IFriendsService, FriendsServiceDb>();
// builder.Services.AddScoped<IAddressesService, AddressesServiceDb>();
// builder.Services.AddScoped<IPetsService, PetsServiceDb>();
// builder.Services.AddScoped<IQuotesService, QuotesServiceDb>();
// // builder.Services.AddScoped<ILoginService, LoginServiceDb>();


//Inject a Service based on active data source,
//E.g. DI will resolve either AdminServiceWapi or AdminServiceDb based on the active data source
//and inject it wherever IAdminService is required
builder.Services.AddScoped<IAdminService>(sp => sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        // FriendsDataSource.WebApi => ActivatorUtilities.CreateInstance<AdminServiceWapi>(sp),
        // _ => ActivatorUtilities.CreateInstance<AdminServiceDb>(sp),
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<AdminServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<AdminServiceDb>(sp),

    });
builder.Services.AddScoped<IFriendsService>(sp => sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        // FriendsDataSource.WebApi => ActivatorUtilities.CreateInstance<FriendsServiceWapi>(sp),
        // _ => ActivatorUtilities.CreateInstance<FriendsServiceDb>(sp),
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<FriendsServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<FriendsServiceDb>(sp),
    });
builder.Services.AddScoped<IAddressesService>(sp => sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        // FriendsDataSource.WebApi => ActivatorUtilities.CreateInstance<AddressesServiceWapi>(sp),
        // _ => ActivatorUtilities.CreateInstance<AddressesServiceDb>(sp),
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<AddressesServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<AddressesServiceDb>(sp),
    });
builder.Services.AddScoped<IPetsService>(sp => sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        // FriendsDataSource.WebApi => ActivatorUtilities.CreateInstance<PetsServiceWapi>(sp),
        // _ => ActivatorUtilities.CreateInstance<PetsServiceDb>(sp),
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<PetsServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<PetsServiceDb>(sp),

    });
builder.Services.AddScoped<IQuotesService>(sp => sp.GetService<IFriendsServiceActive>().ActiveDataSource switch
    {
        // FriendsDataSource.WebApi => ActivatorUtilities.CreateInstance<QuotesServiceWapi>(sp),
        // _ => ActivatorUtilities.CreateInstance<QuotesServiceDb>(sp),
        FriendsDataSource.SQLDatabase => ActivatorUtilities.CreateInstance<QuotesServiceDb>(sp),
        _ => ActivatorUtilities.CreateInstance<QuotesServiceDb>(sp),

    });
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

//Use static files css, html, and js
app.UseStaticFiles();

//Use endpoint routing
app.UseRouting();

//Use Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

//This is the endpoint, Map Razorpages into Pages folder
app.MapRazorPages();

//Mapped Get response example
app.MapGet("/hello", () =>
{
    //read the environment variable ASPNETCORE_ENVIRONMENT
    //Change in launchSettings.json, (not VS2022 Debug/Release)
    var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    var envMyOwn = Environment.GetEnvironmentVariable("MyOwn");

    return $"Hello World!\nASPNETCORE_ENVIRONMENT: {env}\nMyOwn: {envMyOwn}";
});
app.Run();
