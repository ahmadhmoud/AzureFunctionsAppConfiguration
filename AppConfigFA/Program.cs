using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Configuration.AddAzureAppConfiguration(options =>
{
    // Connection string to App Configuration
    string connectionString = Environment.GetEnvironmentVariable("AZURE_APPCONFIG_CONNECTION_STRING") ??
        throw new InvalidOperationException("The environment variable 'AZURE_APPCONFIG_CONNECTION_STRING' is not set or is empty.");

    // Get environment name from app settings to know which keys to load, in prod we will set Azure Function environment variable named AZURE_APPCONFIG_CONNECTION_STRING value to "Production"
    string environmentName = Environment.GetEnvironmentVariable("ENVIRONMENT_NAME") ??
        throw new InvalidOperationException("The environment variable 'ENVIRONMENT_NAME' is not set or is empty.");

    options.Connect(connectionString)
           // Load all keys that start with `Settings:ShippingApp` and have the environment name as a label
           .Select(keyFilter: "Settings:ShippingApp:*", labelFilter: environmentName)
           .ConfigureRefresh(refreshOptions =>
           {
               //  The provider monitors all selected keys. If a change is detected in any of the selected key-values, the entire configuration is reloaded.
               // https://learn.microsoft.com/en-us/azure/azure-app-configuration/howto-best-practices?tabs=dotnet#monitoring-all-selected-keys
               refreshOptions.RegisterAll();
           });
});

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights()
    // Register the App Configuration service
    .AddAzureAppConfiguration();

// Use the registered service to enable dynamic configuration refresh, ensure this line of code is not added before registering the service
builder.UseAzureAppConfiguration();

builder.Build().Run();
