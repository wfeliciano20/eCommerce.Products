using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class GetProduct
    {
        public record Response(Guid ProductId, string ProductName, string Category, double? UnitPrice, int? QuantityInStock);
        
        public static Response MapToResponse(this Product product)
        {
            return new Response(product.ProductId, product.ProductName, product.Category, product.UnitPrice, product.QuantityInStock);
        }
        
        public class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("/api/products/search/product-id/{productId:guid}", Handler)
                    .WithName("GetProduct")
                    .Produces<Response>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status404NotFound)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }
        
        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger, Guid productId)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("GetProduct", new { ProductId = productId });

            try
            {
                Product? product = await context.Products.FindAsync(productId);
                
                stopwatch.Stop();

                if (product is null)
                {
                    logger.LogProductNotFound(productId);
                    logger.LogOperationCompleted("GetProduct", stopwatch.Elapsed);
                    return TypedResults.NotFound();
                }
                else
                {
                    logger.LogProductRetrieved(product.ProductId, product.ProductName);
                    logger.LogOperationCompleted("GetProduct", stopwatch.Elapsed);
                    return TypedResults.Ok(product.MapToResponse());
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("GetProduct", ex);
                logger.LogOperationCompleted("GetProduct", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
