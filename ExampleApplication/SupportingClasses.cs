using Microsoft.EntityFrameworkCore;

namespace ExampleApplication
{
    public class OrdersDbContext : DbContext
    {
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    }

    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime CreatedUtc { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Total { get; set; }
        public List<OrderLine> Lines { get; set; } = new();
    }

    public class OrderLine
    {
        public int Id { get; set; }
        public Guid OrderId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public interface IEmailSender
    {
        Task SendOrderConfirmationAsync(Guid orderId, CancellationToken ct);
    }

    public enum OrderStatus { Pending, Confirmed, Cancelled }

    public record OrderItemDto(string Sku, int Quantity, decimal Price);

    public record OrderDto(Guid Id, decimal Total, int LineCount);
}
