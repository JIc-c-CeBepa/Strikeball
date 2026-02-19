namespace Strikeball.Api.DTO
{
    public class CartItemDTO
    {
        
        public int IdCartItem { get; set; }
        public int CartId { get; set; }
        public int GoodId { get; set; }
        public int Amount { get; set; }
        public byte[]? ImageGood { get; set; }
        public string? NameGood { get; set; }
        public decimal Price { get; set; }

        public string Category { get; set; }


    }
}
