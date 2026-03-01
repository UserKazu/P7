using KazuStore.Domain.Entities;
using MediatR;
using System.Collections.Generic;

namespace KazuStore.Application.Queries
{
    public class GetAllProductsQuery : IRequest<IEnumerable<Product>>
    {
    }
}
