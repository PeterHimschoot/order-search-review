namespace OrderSearch.Api.Data;

public static class SeedData
{
  // Recreates the database on every start, so each demo run begins with the same orders.
  public static async Task ResetDatabaseAsync(IServiceProvider services)
  {
    using IServiceScope scope = services.CreateScope();
    ShopDbContext db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();

    await db.Database.EnsureDeletedAsync();
    await db.Database.EnsureCreatedAsync();

    db.Orders.AddRange(
    [
      new Order { Customer = "Alice", Product = "Mechanical keyboard", Total = 129.00m },
      new Order { Customer = "Alice", Product = "USB-C dock", Total = 89.50m },
      new Order { Customer = "Bob", Product = "27-inch monitor", Total = 349.00m },
      new Order { Customer = "Carol", Product = "Noise-cancelling headset", Total = 219.99m }
    ]);
    await db.SaveChangesAsync();
  }
}
