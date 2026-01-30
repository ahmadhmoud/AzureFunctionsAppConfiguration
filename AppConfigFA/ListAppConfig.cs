using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AppConfigFA;

public class ListAppConfig
{
    private readonly ILogger<ListAppConfig> _logger;

    private readonly IConfiguration _configuration;
    public ListAppConfig(ILogger<ListAppConfig> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    [Function("ShipmentDetails")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        // Read configuration values from App Configuration

        string environmentName = _configuration["Settings:ShippingApp:EnvironmentName"] ?? throw new InvalidOperationException("Unable to get Settings:ShippingApp:EnvironmentName from App Configuration");

        string shippingProvider = _configuration["Settings:ShippingApp:Provider"] ?? throw new InvalidOperationException("Unable to get Settings:ShippingApp:Provider from App Configuration"); ;

        // Return the configuration values in the response
        return new OkObjectResult($"Welcome to Azure Functions, you are running '{environmentName}' environment, shipping provider is '{shippingProvider}'");
    }
}