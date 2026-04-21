using MediatR;

namespace PizzaApp.Application.Features.Customers.Commands.DeleteCustomer;
public class DeleteCustomerHandler(ICustomerRepository customerRepository) : IRequestHandler<DeleteCustomerCommand, bool>
{
    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        return await customerRepository.DeleteCustomerAsync(request.Id);
    }
}