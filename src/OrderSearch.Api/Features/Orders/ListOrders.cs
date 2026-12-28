using Microsoft.EntityFrameworkCore;
using OrderSearch.Api.Data;

namespace OrderSearch.Api.Features.Orders;

public static class ListOrders
{
  public static async Task<List<Order>> HandleAsync(ShopDbContext db)
  {
    return await db.Orders.OrderBy(order => order.Id).ToListAsync();
  }
}
