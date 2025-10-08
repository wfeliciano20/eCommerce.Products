using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using FluentValidation;
using FluentValidation.Results;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class UpdateProduct
    {
        public record Request(Guid ProductId, string ProductName, string Category, double? UnitPrice, int? QuantityInStock);
        public record Response(Guid ProductId, string ProductName, string Category, double? UnitPrice, int? QuantityInStock);
        
        public static Product MapToProduct(this Request request)
        {
            return new Product
            {
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                Category = request.Category,
                UnitPrice = request.UnitPrice,
                QuantityInStock = request.QuantityInStock
            };
        }
        
        public static Response MapToResponse(Product product)
        {
            return new Response(product.ProductId, product.ProductName, product.Category, product.UnitPrice, product.QuantityInStock);
        }
        
        public sealed class Validator : AbstractValidator<Product>
        {
            public Validator()
            {
                RuleFor(p => p.ProductId).NotEmpty().WithMessage("ProductId is required.");
                RuleFor(p => p.ProductName).NotEmpty().WithMessage("ProductName is required.");
                RuleFor(p => p.Category).NotEmpty().WithMessage("Category is required.");
                RuleFor(p => p.UnitPrice).GreaterThanOrEqualTo(0).When(p => p.UnitPrice.HasValue).WithMessage("UnitPrice must be non-negative.");
                RuleFor(p => p.QuantityInStock).GreaterThanOrEqualTo(0).When(p => p.QuantityInStock.HasValue).WithMessage("QuantityInStock must be non-negative.");
            }
        }
        
        public class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapPut("/api/products", Handler)
                    .WithName("UpdateProduct")
                    .Produces<Response>(StatusCodes.Status200OK)
                    .Produces(StatusCodes.Status400BadRequest)
                    .Produces(StatusCodes.Status404NotFound)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }
        
        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger, Request request)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("UpdateProduct", request);

            try
            {
                Product productToUpdate = request.MapToProduct();
                Validator validator = new();
                ValidationResult validatorResult = await validator.ValidateAsync(productToUpdate);
                
                if (!validatorResult.IsValid)
                {
                    var errors = validatorResult.Errors.ToDictionary(
                        e => e.PropertyName, 
                        e => new[] { e.ErrorMessage });
                    
                    logger.LogValidationError("UpdateProduct", errors);
                    
                    // Throw ValidationException to be handled by global exception middleware
                    throw new ValidationException(validatorResult.Errors);
                }
                
                Product? existingProduct = await context.Products.FindAsync(request.ProductId);

                if (existingProduct is null)
                {
                    logger.LogProductNotFound(request.ProductId);
                    return TypedResults.NotFound();
                }

                existingProduct.ProductName = productToUpdate.ProductName;
                existingProduct.Category = productToUpdate.Category;
                existingProduct.UnitPrice = productToUpdate.UnitPrice;
                existingProduct.QuantityInStock = productToUpdate.QuantityInStock;

                context.Products.Update(existingProduct);
                int affectedRows = await context.SaveChangesAsync();

                stopwatch.Stop();

                if (affectedRows == 0)
                {
                    logger.LogDatabaseError("UpdateProduct", new InvalidOperationException("No rows affected during product update"));
                    logger.LogOperationCompleted("UpdateProduct", stopwatch.Elapsed);
                    return TypedResults.InternalServerError("An error occurred while updating the product.");
                }
                else
                {
                    logger.LogProductUpdated(existingProduct.ProductId, existingProduct.ProductName);
                    logger.LogOperationCompleted("UpdateProduct", stopwatch.Elapsed);
                    return TypedResults.Ok(MapToResponse(existingProduct));
                }
            }
            catch (ValidationException)
            {
                // Re-throw validation exceptions to be handled by global middleware
                stopwatch.Stop();
                logger.LogOperationCompleted("UpdateProduct", stopwatch.Elapsed);
                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("UpdateProduct", ex);
                logger.LogOperationCompleted("UpdateProduct", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
