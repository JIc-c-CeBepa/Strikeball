namespace Strikeball.Api.Requests
{
    public class ImageLoadRequest
    {
        public IFormFile FormFile {  get; set; }
        public int UserId { get; set; }
    }
}
