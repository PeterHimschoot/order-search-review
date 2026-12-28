namespace OrderSearch.Api.Features.Orders;

public static class OrderEndpoints
{
  public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
  {
    RouteGroupBuilder orders = app.MapGroup("/orders");

    orders.MapGet("/", ListOrders.HandleAsync);
    orders.MapGet("/search", SearchOrders.HandleAsync).RequireAuthorization();
  }
}
