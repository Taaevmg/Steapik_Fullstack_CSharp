public static class ApplicationServiceCollectionExtension
{
    public static IServiceCollection AddServiceCollection(
        this IServiceCollection services,
        ConfigurationManager configurationManager)
    {
        services.AddControllers();
services.AddSingleton<DataContext>();
var StringConnection = configurationManager.GetConnectionString("SqliteStringConnection");
services.AddSingleton<IStorage>(new SqliteStorage(StringConnection));
services.AddCors(opt => 
opt.AddPolicy("CorsPolicy",policy =>
{
    policy.AllowAnyMethod()
    .AllowAnyHeader()
    .WithOrigins(configurationManager["client"]);
}));
services.AddSwaggerGen();

        return services;
    }
}