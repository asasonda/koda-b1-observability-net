using KodaStore.Application.DTOs;
using KodaStore.Domain.Entities;
using KodaStore.Application.Repositories;
using Microsoft.Extensions.Logging;

namespace KodaStore.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository repository, ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        _logger.LogDebug("Get Product {ProductCode}", cancellationToken);
        var products = await _repository.GetAllAsync(cancellationToken);
        if(products is null)
        {
            _logger.LogInformation("Data product kosong");
            return null!;
        }

        return products.Select(ProductResponse.FromModel).ToArray();
    }

    public async Task<ProductResponse?> GetByCodeAsync(
        string productCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(productCode)
            || productCode.Trim().Length > 30)
        {
            return null;
        }

        var product = await _repository.GetByCodeAsync(
            productCode,
            cancellationToken);

        return product is null
            ? null
            : ProductResponse.FromModel(product);
    }

    public async Task<ProductResponse?> CreateAsync(
        ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = new Product(
            request.ProductCode,
            request.Name,
            request.Price,
            request.Stock,
            request.Category);

        var created = await _repository.TryAddAsync(
            product,
            cancellationToken);

        return created
            ? ProductResponse.FromModel(product)
            : null;
    }

    public async Task<ProductResponse?> UpdateAsync(
        string productCode,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("update product {ProductCode}", productCode);
        var product = new Product(
            productCode,
            request.Name,
            request.Price,
            request.Stock,
            request.Category);

        var updated = await _repository.TryUpdateAsync(
            product,
            cancellationToken);

        return updated
            ? ProductResponse.FromModel(product)
            : null;
    }

    public Task<bool> DeleteAsync(
        string productCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(productCode)
            || productCode.Trim().Length > 30)
        {
            return Task.FromResult(false);
        }

        return _repository.TryDeleteAsync(
            productCode,
            cancellationToken);
    }
}
