using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;

namespace WoodworkingWorkshop.Repositories.Implementations
{
    internal class OrderRepository : IOrderRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(DataContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Order> ReadOrders()
        {
            return _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .ToList();
        }

        public void CreateOrder(Order order)
        {
            _logger.LogInformation("Создание заказа");
            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }
}