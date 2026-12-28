using Microsoft.EntityFrameworkCore;
using OrderSearch.Api.Data;
using OrderSearch.Api.Features.Orders;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// A local SQLite file without credentials, so this connection string holds no secret.
builder.Services.AddDbContext<ShopDbContext>(options => options.UseSqlite("Data Source=orders.db"));

WebApplication app = builder.Build();

await SeedData.ResetDatabaseAsync(app.Services);

app.MapOrderEndpoints();

app.Run();
