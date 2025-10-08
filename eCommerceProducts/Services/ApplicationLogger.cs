namespace eCommerceProducts.Services;

public interface IApplicationLogger
{
    void LogProductCreated(Guid productId, string productName);
    void LogProductUpdated(Guid productId, string productName);
    void LogProductDeleted(Guid productId);
    void LogProductNotFound(Guid productId);
    void LogProductsRetrieved(int count);
    void LogProductRetrieved(Guid productId, string productName);
    void LogProductSearchPerformed(string searchTerm, int resultCount);
    void LogValidationError(string operation, IDictionary<string, string[]> errors);
    void LogDatabaseError(string operation, Exception exception);
    void LogOperationStarted(string operation, object? parameters = null);
    void LogOperationCompleted(string operation, TimeSpan duration);
}

public class ApplicationLogger : IApplicationLogger
{
    private readonly ILogger<ApplicationLogger> _logger;

    public ApplicationLogger(ILogger<ApplicationLogger> logger)
    {
        _logger = logger;
    }

    public void LogProductCreated(Guid productId, string productName)
    {
        _logger.LogInformation("Product created successfully. ProductId: {ProductId}, ProductName: {ProductName}", 
            productId, productName);
    }

    public void LogProductUpdated(Guid productId, string productName)
    {
        _logger.LogInformation("Product updated successfully. ProductId: {ProductId}, ProductName: {ProductName}", 
            productId, productName);
    }

    public void LogProductDeleted(Guid productId)
    {
        _logger.LogInformation("Product deleted successfully. ProductId: {ProductId}", productId);
    }

    public void LogProductNotFound(Guid productId)
    {
        _logger.LogWarning("Product not found. ProductId: {ProductId}", productId);
    }

    public void LogProductsRetrieved(int count)
    {
        _logger.LogInformation("Products retrieved successfully. Count: {Count}", count);
    }

    public void LogProductRetrieved(Guid productId, string productName)
    {
        _logger.LogInformation("Product retrieved successfully. ProductId: {ProductId}, ProductName: {ProductName}", 
            productId, productName);
    }

    public void LogProductSearchPerformed(string searchTerm, int resultCount)
    {
        _logger.LogInformation("Product search performed. SearchTerm: {SearchTerm}, ResultCount: {ResultCount}", 
            searchTerm, resultCount);
    }

    public void LogValidationError(string operation, IDictionary<string, string[]> errors)
    {
        _logger.LogWarning("Validation error in {Operation}. Errors: {@Errors}", operation, errors);
    }

    public void LogDatabaseError(string operation, Exception exception)
    {
        _logger.LogError(exception, "Database error occurred during {Operation}", operation);
    }

    public void LogOperationStarted(string operation, object? parameters = null)
    {
        if (parameters != null)
        {
            _logger.LogDebug("Starting operation: {Operation} with parameters: {@Parameters}", operation, parameters);
        }
        else
        {
            _logger.LogDebug("Starting operation: {Operation}", operation);
        }
    }

    public void LogOperationCompleted(string operation, TimeSpan duration)
    {
        _logger.LogDebug("Completed operation: {Operation} in {Duration}ms", operation, duration.TotalMilliseconds);
    }
}