using Microsoft.Extensions.DependencyInjection;
using PeopleManager.Sdk.DelegatingHandlers;

namespace PeopleManager.Sdk.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Installs the PeopleManager API SDK services into the IServiceCollection with the specified base string Uri.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        public static IServiceCollection InstallApi(this IServiceCollection services, string baseUrl)
        {
            return services.InstallApi(new Uri(baseUrl));
        }

        /// <summary>
        /// Installs the PeopleManager API SDK services into the IServiceCollection with the specified base Uri.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="baseUri"></param>
        /// <returns></returns>
        public static IServiceCollection InstallApi(this IServiceCollection services, Uri baseUri)
        {
            services.AddScoped<AuthorizationHandler>();

            services.AddHttpClient("PeopleManagerApi", client =>
            {
                client.BaseAddress = baseUri;
            }).AddHttpMessageHandler<AuthorizationHandler>();

            services.AddScoped<FunctionSdkService>();
            services.AddScoped<IdentitySdkService>();
            services.AddScoped<PersonSdkService>();

            return services;
        }
    }
}
