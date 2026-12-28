using Microsoft.EntityFrameworkCore;
using OrderSearch.Api.Data;

namespace OrderSearch.Api.Features.Orders;

public static class SearchOrders
{
  public static async Task<List<Order>> HandleAsync(string customer, ShopDbContext db)
  {
    return await db.Orders
      .FromSqlRaw($"SELECT * FROM Orders WHERE Customer = '{customer}'")
      .ToListAsync();
  }
}
