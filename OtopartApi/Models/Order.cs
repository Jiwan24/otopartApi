namespace OtopartApi.Models
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }

        public string CustomerName { get; set; } = "";
        public string Address { get; set; } = "";
        public List<OrderItem> Items { get; set; } = new();
    }
}
