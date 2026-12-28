using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using OrderSearch.Api.Data;
using OrderSearch.Api.Features.Orders;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// A local SQLite file without credentials, so this connection string holds no secret.
builder.Services.AddDbContext<ShopDbContext>(options => options.UseSqlite("Data Source=orders.db"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddAuthorization();

WebApplication app = builder.Build();

await SeedData.ResetDatabaseAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();

app.MapOrderEndpoints();

app.Run();
