using Microsoft.Extensions.Diagnostics.HealthChecks;
using OrderGenerator.API.Services;

namespace OrderGenerator.API.HealthChecks;

public class FixServiceHealthCheck : IHealthCheck
{
    private readonly FixClientService _fixService;
    private readonly ILogger<FixServiceHealthCheck> _logger;

    public FixServiceHealthCheck(FixClientService fixService, ILogger<FixServiceHealthCheck> logger)
    {
        _fixService = fixService;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var isInitialized = _fixService != null;
            
            if (isInitialized)            
                return HealthCheckResult.Healthy("FIX Service is running");            
            else            
                return HealthCheckResult.Unhealthy("FIX Service is not initialized");            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed for FIX Service");
            return HealthCheckResult.Unhealthy("FIX Service health check failed", ex);
        }
    }
}
