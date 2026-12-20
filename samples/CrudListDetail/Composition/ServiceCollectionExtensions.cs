using Microsoft.Extensions.DependencyInjection;
using SastrugiUI.Samples.CrudListDetail.Data;
using SastrugiUI.Samples.CrudListDetail.Services;
using SastrugiUI.Samples.CrudListDetail.ViewModels;

namespace SastrugiUI.Samples.CrudListDetail.Composition;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCrudListDetailServices(this IServiceCollection services)
    {
        services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
        services.AddSingleton<CustomerGridDataSource>();
        services.AddSingleton<ISnackbarNotifier, SnackbarNotifier>();
        services.AddSingleton<ISnackbarHostAccessor, SnackbarHostAccessor>();

        services.AddSingleton<CustomerDetailViewModel>();
        services.AddSingleton<ShellViewModel>();

        return services;
    }
}
