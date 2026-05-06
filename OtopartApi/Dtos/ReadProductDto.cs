namespace OtopartApi.Dtos
{
    public class ReadProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = ""; // 🔥 ini penting
        public string ImageUrl { get; set; } = "";
    }
}
