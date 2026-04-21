using MediatR;
using PizzaApp.Application.Features.MenuItems.Commands.DeleteMenuItem;
using PizzaApp.Application.Interfaces;

public class DeleteMenuItemHandler(IMenuItemRepository menuItemRepository) : IRequestHandler<DeleteMenuItemCommand, bool>
{
    public async Task<bool> Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
    {
        return await menuItemRepository.DeleteMenuItemAsync(request.Id);
    }
}