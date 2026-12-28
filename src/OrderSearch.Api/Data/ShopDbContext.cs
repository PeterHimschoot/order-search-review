using Microsoft.EntityFrameworkCore;

namespace OrderSearch.Api.Data;

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
  public DbSet<Order> Orders => Set<Order>();
}
