using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class DeleteProduct
    {
        public class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                _ = app.MapDelete("/api/products/{productId:guid}", Handler)
                    .WithName("DeleteProduct")
                    .Produces(StatusCodes.Status204NoContent)
                    .Produces(StatusCodes.Status404NotFound)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }
        
        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger, Guid productId)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("DeleteProduct", new { ProductId = productId });

            try
            {
                Product? existingProduct = await context.Products.FindAsync(productId);
                if (existingProduct is null)
                {
                    logger.LogProductNotFound(productId);
                    return TypedResults.NotFound();
                }

                context.Products.Remove(existingProduct);
                await context.SaveChangesAsync();
                
                stopwatch.Stop();
                logger.LogProductDeleted(productId);
                logger.LogOperationCompleted("DeleteProduct", stopwatch.Elapsed);
                
                return TypedResults.NoContent();
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("DeleteProduct", ex);
                logger.LogOperationCompleted("DeleteProduct", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
