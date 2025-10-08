using eCommerceProducts.Data;
using eCommerceProducts.Endpoints;
using eCommerceProducts.Services;
using FluentValidation;
using FluentValidation.Results;
using System.Diagnostics;

namespace eCommerceProducts.Features.Products
{
    public static class CreateProduct
    {
        public record Request(string ProductName, string Category, double? UnitPrice, int? QuantityInStock);
        public record Response(Guid ProductId, string ProductName, string Category, double? UnitPrice, int? QuantityInStock);
        
        public static Product MapToProduct(this Request request)
        {
            return new Product
            {
                ProductId = Guid.NewGuid(),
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
                app.MapPost("/api/products", Handler)
                    .WithName("CreateProduct")
                    .Produces<Response>(StatusCodes.Status201Created)
                    .Produces(StatusCodes.Status400BadRequest)
                    .Produces(StatusCodes.Status500InternalServerError);
            }
        }
        
        public static async Task<IResult> Handler(AppDbContext context, IApplicationLogger logger, Request request)
        {
            var stopwatch = Stopwatch.StartNew();
            logger.LogOperationStarted("CreateProduct", request);

            try
            {
                Product productToCreate = request.MapToProduct();

                Validator validator = new();
                ValidationResult validatorResult = await validator.ValidateAsync(productToCreate);

                if (!validatorResult.IsValid)
                {
                    var errors = validatorResult.Errors.ToDictionary(
                        e => e.PropertyName, 
                        e => new[] { e.ErrorMessage });
                    
                    logger.LogValidationError("CreateProduct", errors);
                    
                    // Throw ValidationException to be handled by global exception middleware
                    throw new ValidationException(validatorResult.Errors);
                }

                context.Products.Add(productToCreate);
                int result = await context.SaveChangesAsync();

                stopwatch.Stop();

                if (result > 0)
                {
                    logger.LogProductCreated(productToCreate.ProductId, productToCreate.ProductName);
                    logger.LogOperationCompleted("CreateProduct", stopwatch.Elapsed);
                    return TypedResults.Created($"/api/products/search/product-id/{productToCreate.ProductId}", MapToResponse(productToCreate));
                }
                else
                {
                    logger.LogDatabaseError("CreateProduct", new InvalidOperationException("No rows affected during product creation"));
                    logger.LogOperationCompleted("CreateProduct", stopwatch.Elapsed);
                    return TypedResults.InternalServerError("An error occurred while creating the product.");
                }
            }
            catch (ValidationException)
            {
                // Re-throw validation exceptions to be handled by global middleware
                stopwatch.Stop();
                logger.LogOperationCompleted("CreateProduct", stopwatch.Elapsed);
                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogDatabaseError("CreateProduct", ex);
                logger.LogOperationCompleted("CreateProduct", stopwatch.Elapsed);
                throw; // Re-throw to let global exception handler manage it
            }
        }
    }
}
