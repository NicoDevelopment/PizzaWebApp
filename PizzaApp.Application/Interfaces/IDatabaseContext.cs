using PizzaApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace PizzaApp.Application.Interfaces;
public interface IDatabaseContext
{
    DbSet<MenuItem> MenuItems { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}