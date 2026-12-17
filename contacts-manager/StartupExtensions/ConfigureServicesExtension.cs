using System.Globalization;
using contacts.Filters.ActionFilters;
using Entities;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Repositories;
using RepositoryContracts;
using ServiceContracts;
using Services;

namespace contacts.StartupExtensions;

public static class ConfigureServicesExtension
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        ExcelPackage.License.SetNonCommercialPersonal("Tino");

        var culture = new CultureInfo("en-GB");

        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new TypeFilterAttribute(typeof(ResponseHeaderActionFilter))
            {
                Arguments = new object[]
                {
                    "My-Key-From-Global",
                    "My-Value-From-Global"
                }
            });
        });

        //add services into IoC container
        services.AddScoped<ICountriesRepository, CountriesRepository>();
        services.AddScoped<IPersonsRepository, PersonsRepository>();
        services.AddScoped<ICountriesService, CountriesService>();
        
        services.AddScoped<IPersonsGetterService, PersonsGetterServiceWithFewExcelFields>();
        //services.AddScoped<IPersonsGetterService, PersonsGetterServiceChild>();
        services.AddScoped<PersonsGetterService, PersonsGetterService>();
        
        services.AddScoped<IPersonsAdderService, PersonsAdderService>();
        services.AddScoped<IPersonsSorterService, PersonsSorterService>();
        services.AddScoped<IPersonsUpdaterService, PersonsUpdaterService>();
        services.AddScoped<IPersonsDeleterService, PersonsDeleterService>();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));
        
        services.AddHttpLogging(options =>
        {
            options.LoggingFields =
                HttpLoggingFields.RequestProperties | HttpLoggingFields.ResponsePropertiesAndHeaders;
        });
        
        return services;
    }
}