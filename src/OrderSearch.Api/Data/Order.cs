namespace OrderSearch.Api.Data;

public class Order
{
  public int Id { get; set; }
  public required string Customer { get; set; }
  public required string Product { get; set; }
  public decimal Total { get; set; }
}
