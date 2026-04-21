using PizzaApp.Domain.Entities;
using PizzaApp.Infrastructure.Persistence;

namespace PizzaApp.Infrastructure.Repositories;

public class CustomerRepository(DatabaseContext dbContext) : ICustomerRepository
{
    public async Task AddCustomerAsync(Customer customer)
    {
        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await dbContext.Customers.FindAsync(id);
    }

    public async Task UpdateCustomerAsync(Customer customer)
    {
        dbContext.Customers.Update(customer);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await dbContext.Customers.FindAsync(id);
        if (customer is not null)
        {
            dbContext.Customers.Remove(customer);
            await dbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }
}