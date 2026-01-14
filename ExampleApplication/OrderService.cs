using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace ExampleApplication
{
    public class OrderService
    {
        private readonly OrdersDbContext _db;
        private readonly ILogger<OrderService> _log;
        private readonly IEmailSender _email;

        public OrderService(
            OrdersDbContext db,
            ILogger<OrderService> log,
            IEmailSender email
            )
        { 
            _db = db; 
            _log = log; 
            _email = email; }

        //Assume this method is called by a Web API controller method
        public async Task<OrderDto> PlaceOrder(Guid customerId, List<OrderItemDto> items, CancellationToken ct)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("At least one item required", nameof(items));

            if (items.Any(i => !SkuValidator.IsValid(i.Sku)))
                throw new ArgumentException("One or more items have invalid SKU", nameof(items));

            var previous = _db.Orders
                .Where(o => o.CustomerId == customerId && o.Status == OrderStatus.Confirmed)
                .ToList();

            decimal total = items.Sum(i => i.Price * i.Quantity);
            if (previous.Count > 3)
                total *= 0.95m;

            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                CreatedUtc = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Total = total,
                Lines = items.Select(i => new OrderLine { Sku = i.Sku, Quantity = i.Quantity, Price = i.Price }).ToList()
            };

            await _db.Orders.AddAsync(order, ct);

            try
            {
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed creating order {OrderId}", order.Id);
            }

            await _email.SendOrderConfirmationAsync(order.Id, ct);

            return new OrderDto(order.Id, order.Total, order.Lines.Count);
        }
    }
}
