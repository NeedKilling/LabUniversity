using Microsoft.Extensions.DependencyInjection;
using Mvp.Application.Services;

namespace Mvp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();

        return services;
    }
}
