using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PizzaApp.Application.Behaviours;
using PizzaApp.Application.Mappings;


namespace PizzaApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        services.AddAutoMapper(cfg=> cfg.AddProfile<MappingProfile>());

        return services;
    }
}