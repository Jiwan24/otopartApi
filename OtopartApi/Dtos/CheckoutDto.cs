namespace OtopartApi.Dtos
{
    public class CheckoutDto
    {
        public int CartId { get; set; }
        public string CustomerName { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
