namespace ApiStr
{
    public class CreateGoodRequest
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Manufacturer { get; set; }
        public string Material { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
