namespace KazuStore.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public string Photo { get; private set; }

        public Product(string name, decimal price, string photo)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("«Product name cannot be null or empty»");
            }

            if (price < 0)
            {
                throw new ArgumentException("«Price cannot be negative»");
            }

            Name = name;
            Price = price;
            Photo = photo;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
            {
                throw new ArgumentException("«Price cannot be negative»");
            }
            Price = newPrice;
        }
    }
}
