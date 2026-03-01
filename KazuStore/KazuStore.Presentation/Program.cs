using KazuStore.Application.Commands;
using KazuStore.Application.Queries;
using KazuStore.Domain.Interfaces;
using KazuStore.Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace KazuStore.Presentation
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // 1
            var services = new ServiceCollection();
            //Register 
            services.AddSingleton<IProductRepository, InMemoryProductRepository>();
            //MediatR
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));
            var serviceProvider = services.BuildServiceProvider();
            // 2
            var mediator = serviceProvider.GetRequiredService<IMediator>();
            Console.WriteLine("«--- Starting KazuStore App ---»");
            // 3
            var createCommand = new CreateProductCommand
            {
                Name = "Special Kazu Keyboard",
                Price = 150.00m,
                Photo = "keyboard.png"
            };
            var newProductId = await mediator.Send(createCommand);
            Console.WriteLine($"«Created new product, received ID: {newProductId}»");
            // 4
            Console.WriteLine("«--- Fetching all products ---»");
            var products = await mediator.Send(new GetAllProductsQuery());

            foreach (var product in products)
            {
                Console.WriteLine($"«Product List Item: [{product.Id}] {product.Name} - ${product.Price}»");
            }         
            Console.WriteLine("«--- Finished ---»");
        }
    }
}
