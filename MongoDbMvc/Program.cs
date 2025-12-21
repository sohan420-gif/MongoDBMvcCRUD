using MongoDB.Driver;
using MongoDbMvc.Config;
using MongoDbMvc.MongoDBRepository.IRepository;
using MongoDbMvc.MongoDBRepository.Repository;
using MongoDbMvc.MongoDbService;
using MongoDbMvc.MongoDbService.Service;

var builder = WebApplication.CreateBuilder(args);

////   Bind MongoDbSettings from appsettings.json
//builder.Services.Configure<MongoDbSettings>(
//    builder.Configuration.GetSection("MongoDbSettings"));

//  Register MongoClient using ConnectionString
//builder.Services.AddSingleton<IMongoClient>(sp =>
//{
//    var connectionString = builder.Configuration.GetConnectionString("MongoDb");
//    return new MongoClient(connectionString);
//});

// 3 Get database instance using DatabaseName from settings
//builder.Services.AddSingleton(sp =>
//{
//    var mongoSettings = sp.GetRequiredService<
//        Microsoft.Extensions.Options.IOptions<MongoDbSettings>>().Value;

//    var client = sp.GetRequiredService<IMongoClient>();
//    return client.GetDatabase(mongoSettings.DatabaseName);
//});

builder.Services.AddSingleton<MongoDbContext>();
 
// Register Repository Layer
builder.Services.AddScoped<AccountRepository>();
// Register Service Layer
builder.Services.AddScoped< AccountService>();

// MVC Controllers
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Student}/{id?}");

app.Run();
