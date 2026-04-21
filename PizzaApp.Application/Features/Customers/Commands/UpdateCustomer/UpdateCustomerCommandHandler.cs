using AutoMapper;
using MediatR;
using PizzaApp.Application.DTOs;

namespace PizzaApp.Application.Features.Customers.Commands.UpdateCustomer;
public class UpdateCustomerCommandHandler(ICustomerRepository customerRepository, IMapper mapper):IRequestHandler<UpdateCustomerCommand, CustomerDTO>
{
    public async Task<CustomerDTO> Handle(UpdateCustomerCommand command,CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetCustomerByIdAsync(command.Id);

        mapper.Map(command, customer);
        
        await customerRepository.UpdateCustomerAsync(customer!);

        return mapper.Map<CustomerDTO>(customer);
    }

}