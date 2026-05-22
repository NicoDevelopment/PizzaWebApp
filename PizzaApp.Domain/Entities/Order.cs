using PizzaApp.Domain.Enums;

namespace PizzaApp.Domain.Entities;
public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public  Customer? Customer { get; set; }

    public  List<OrderItem> OrderItems { get; set; } = [];

    public  DateTime OrderDateTime { get; set; }

    public  DateTime UpdatedOrderDateTime { get; set; }

    public  decimal TotalAmount { get; set; }
    public string DeliveringAddress { get; set; } = "";

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}