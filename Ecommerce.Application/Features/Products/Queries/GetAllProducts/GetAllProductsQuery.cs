using Ecommerce.Domain.Entities;
using MediatR;

namespace Ecommerce.Application.Features.Products.Queries.GetAllProducts;

public record GetAllProductsQuery
    : IRequest<List<Product>>;