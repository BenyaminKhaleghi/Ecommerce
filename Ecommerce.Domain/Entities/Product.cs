using Ecommerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }

        private Product()
        {
        }

        public Product(string name, string description, decimal price, int stockQuantity)
        {
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
        }
        public void UpdateStock(int quantity)
        {
            StockQuantity = quantity;
        }
        public void IncearseStock(int quantity) 
        { 
            StockQuantity += quantity; 
        }
        public void DecearseStock(int quantity) 
        {
            if (StockQuantity < quantity)
                throw new Exception("Insufficient stock.");

            StockQuantity -= quantity;
        }
    }
}
