using KazuStore.Domain.Entities;

namespace KazuStore.Domain.Interfaces
{
    public interface IProductProxy
    {
        Task<Product?> FetchProductFromExternalSystemAsync(Guid externalId, CancellationToken cancellationToken = default);
    }
}
