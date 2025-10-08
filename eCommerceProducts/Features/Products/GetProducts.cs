using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class GetProducts
    {
        public record Response(List<GetProduct.Response> Products);

        public static Response MapToResponse(this IEnumerable<Product> products)
        {
            return new Response(products.Select(GetProduct.MapToResponse).ToList());
        }

        public class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("/api/products", Handler)
                    .WithName("GetProducts")
                    .Produces<Response>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }

        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("GetProducts");

            try
            {
                List<Product> products = await context.Products.ToListAsync();

                stopwatch.Stop();
                logger.LogProductsRetrieved(products.Count);
                logger.LogOperationCompleted("GetProducts", stopwatch.Elapsed);

                return TypedResults.Ok(products.MapToResponse());
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("GetProducts", ex);
                logger.LogOperationCompleted("GetProducts", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
