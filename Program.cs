using Microsoft.EntityFrameworkCore;
using TechDesk.Data;
// store the created builder in var-builder 
// register service, set configuration
var builder = WebApplication.CreateBuilder(args);

// MVC services and OpenAPI services are registered in the DI container
builder.Services.AddControllersWithViews();
// a instruction machine readable 
builder.Services.AddOpenApi();

/*
register the TechDeskDbContext to ASP.NET Core Dependency Injection container, 
and configure it to use SQL Server with the connection string from appsettings.json,
so that we can inject it into our controller
*/

//generic method type argument  e.g. List<int>, 表示我们要注册的 DbContext Type-> TechDeskDbContext
builder.Services.AddDbContext<TechDeskDbContext>(options =>
// receive a param-options, and configure it by SQL SERVER
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
// read the connection string: poweshell: dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."
//通常每个 HTTP Request Scope 会使用一个 DbContext 实例。请求结束时，DI Container 会负责释放它。
//builder → 负责构建前的 Configuration。



//app → 构建完成后的 Web Application

var app = builder.Build();

// Add the demo records the first time the application starts with an empty database.
using (var scope = app.Services.CreateScope())
{
    var dbContext =
     scope.ServiceProvider.GetRequiredService<TechDeskDbContext>();
    await DbInitializer.InitializeAsync(dbContext); // 
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//middleware pipeline configuration
//Use... → 通常将 Middleware 加入 Request Pipeline。
//Map... → 通常注册某种 Endpoint / Route。

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();


//MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}") //tamplate pattern for routing, default controller is Home, default action is Index, id is optional
    .WithStaticAssets();

app.Run();
