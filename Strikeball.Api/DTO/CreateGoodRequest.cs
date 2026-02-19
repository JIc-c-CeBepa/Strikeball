namespace Strikeball.Api.DTO
{
    public class CreateGoodRequest
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Manufacturer { get; set; }
        public string Material { get; set; }
        public string Description { get; set; }
        public int AmountOnStorage { get; set; }
        public decimal Price { get; set; }
        public byte[] Photo { get; set; }
        public bool Active { get; set; }
    }
}
