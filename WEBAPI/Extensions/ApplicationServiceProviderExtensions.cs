public static class  ApplicationServiceProviderExtensions
{
    public static IServiceProvider AddCustomService(
                this IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var storage = scope.ServiceProvider.GetService<IStorage>();

        return services;
    }
}