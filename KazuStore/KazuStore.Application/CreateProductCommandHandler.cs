using KazuStore.Domain.Entities;
using KazuStore.Domain.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace KazuStore.Application.Commands
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Name, request.Price, request.Photo);
            await _productRepository.AddAsync(product, cancellationToken);
            Console.WriteLine($"«Product successfully created with ID: {product.Id}»");
            return product.Id;
        }
    }
}
