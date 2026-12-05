using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseInventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
