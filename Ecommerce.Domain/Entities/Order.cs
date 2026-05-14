using Ecommerce.Domain.Common;
using Ecommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; private set; }
        public decimal TotalPrice { get; private set; }
        public List<OrderItem> Items { get; private set; } = new();
        public OrderStatus Status { get; private set; }
        private Order() 
        { }
        public Order(Guid userId)
        {
            UserId = userId;
        }
        public void AddItem(Product product, int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Quantity must be greater than zero.");
            
            var item = new OrderItem(
                product.Id,
                product.Price,
                quantity);
            
            Items.Add(item);

            RecalculatePrice();
        }
        public void MarkAsPaid()
        {
            Status = OrderStatus.Paid;
        }
        private void RecalculatePrice() 
        {
            TotalPrice = Items.Sum(x => x.TotalPrice);
        }
    }
}
