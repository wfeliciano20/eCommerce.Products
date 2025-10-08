using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class GetProductSearch
    {
        public class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("/api/products/search/{searchTerm:string}", Handler)
                    .WithName("GetProductSearch")
                    .Produces<List<GetProduct.Response>>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status404NotFound)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }
        
        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger, string searchTerm)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("GetProductSearch", new { SearchTerm = searchTerm });

            try
            {
                List<Product> products = await context.Products
                    .Where(p => p.ProductName.Contains(searchTerm) || p.Category.Contains(searchTerm))
                    .ToListAsync();

                stopwatch.Stop();
                logger.LogProductSearchPerformed(searchTerm, products.Count);
                logger.LogOperationCompleted("GetProductSearch", stopwatch.Elapsed);

                return products.Count == 0
                    ? TypedResults.NotFound()
                    : TypedResults.Ok(products.Select(GetProduct.MapToResponse).ToList());
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("GetProductSearch", ex);
                logger.LogOperationCompleted("GetProductSearch", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
