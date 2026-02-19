using iText.Layout.Borders;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Strikeball.Api.DTO;
using StrikeBall.Core.Model;
using System.Runtime.CompilerServices;

namespace Strikeball.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        [HttpGet("getCardItemsByUser")]
        public async Task<ActionResult<List<CartItemDTO>>> GetCartItemsByUser(int idUser)
        {
            var user = await StrikeballContext.Instance.Users
                .FirstOrDefaultAsync(u => u.IdUser == idUser);

            if (user == null)
                return BadRequest(new { message = "id пользователя не найден" });

            var cart = await StrikeballContext.Instance.Carts
                .FirstOrDefaultAsync(a => a.IdUser == idUser);

            if (cart == null)
                return NotFound(new { message = "корзина не найдена" });

            var list = await StrikeballContext.Instance.Cartitems
                .Where(a => a.CartId == cart.IdCart)
                .Select(c => new CartItemDTO
                {
                    IdCartItem = c.IdCartItem,
                    CartId = c.CartId,
                    GoodId = c.GoodId,
                    Amount = (int)c.Amount,
                    ImageGood = c.Good.ImageGood,   
                    NameGood = c.Good.NameGood,
                    Price = (decimal)c.Good.Price,
                    Category = c.Good.IdCategoryNavigation.NameCategories
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost("AddItemsByUser")]
        
        public async Task<ActionResult<List<Cartitem>>> AddItemByUser(int idUser, int goodId)
        {
            var cart = StrikeballContext.Instance.Carts.FirstOrDefault(a => a.IdUser == idUser);
            var items = StrikeballContext.Instance.Cartitems.Where(a => a.CartId == cart.IdCart).ToList();
            Good good = StrikeballContext.Instance.Goods.FirstOrDefault(a => a.IdGood == goodId);
            
            
            foreach(var item in items)
            {
                if (item.GoodId == good.IdGood)
                {
                    item.Amount += 1;
                    StrikeballContext.Instance.SaveChanges();
                    return NoContent();
                }
                
            }
            Cartitem cartitem = new Cartitem();
            cartitem.GoodId = goodId;
            cartitem.Amount = 1;
            cartitem.CartId = cart.IdCart;
            StrikeballContext.Instance.Cartitems.Add(cartitem);
            StrikeballContext.Instance.SaveChanges();
            return NoContent();

        }

        [HttpPost("DeleteItemsByUser")]
        public async Task<ActionResult<List<Cartitem>>> DeleteItemByUser(int idUser, int goodId)
        {
            var cart = StrikeballContext.Instance.Carts.FirstOrDefault(a => a.IdUser == idUser);
            List<Cartitem> items = StrikeballContext.Instance.Cartitems.Where(a => a.CartId == cart.IdCart).ToList();
            Good good = StrikeballContext.Instance.Goods.FirstOrDefault(a => a.IdGood == goodId);
            foreach (var item in items)
            {
                if (item.GoodId == good.IdGood)
                {
                    if (item.Amount == 1)
                    {

                        var a = StrikeballContext.Instance.Cartitems
                            .Where(a => a.CartId == cart.IdCart)
                            .FirstOrDefault(u => u.GoodId == goodId);
                        
                        StrikeballContext.Instance.Cartitems.Remove(a);
                        
                        StrikeballContext.Instance.SaveChanges();
                        
                        return NoContent();
                    }
                    else
                    {
                        var a = StrikeballContext.Instance.Cartitems
                            .Where(a => a.CartId == cart.IdCart)
                            .FirstOrDefault(u => u.GoodId == goodId);
                        a.Amount -= 1;
                        StrikeballContext.Instance.SaveChanges();
                        return NoContent();
                    }
                    
                }

            }
            
            return NoContent();

        }

        [HttpGet("ConfirmIrder")]
        public IActionResult DownloadReceipt(int idUser)
        {
            var items = getItems(idUser);
            var total = items.Sum(x => x.Price);
            var orderNumber = new Random().Next(10000, 99999);
            var date = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, stream);

            
            var baseFont = BaseFont.CreateFont(
                BaseFont.HELVETICA,
                "Cp1251",
                BaseFont.NOT_EMBEDDED
            );

            var font = new Font(baseFont, 12);
            var fontBold = new Font(baseFont, 14, Font.BOLD);

            doc.Open();

            doc.Add(new Paragraph("КАССОВЫЙ ЧЕК", fontBold));
            doc.Add(new Paragraph(
                $"Номер заказа: #{StrikeballContext.Instance.Orders.OrderBy(o => o.IdOrder).Last().IdOrder}",
                font
            ));
            doc.Add(new Paragraph($"Дата: {date}", font));
            doc.Add(new Paragraph("----------------------------------------", font));

            foreach (var item in items)
            {
                doc.Add(new Paragraph(
                    $"{item.NameGood}\n" +
                    $"  {item.Amount} × {item.Price / item.Amount:0.00} = {item.Price:0.00} руб.",
                    font
                ));
            }

            doc.Add(new Paragraph("----------------------------------------", font));
            doc.Add(new Paragraph($"ИТОГО: {total:0.00} руб.", fontBold));
            doc.Add(new Paragraph("\nСпасибо за покупку!", font));

            doc.Close();

            return File(stream.ToArray(), "application/pdf", $"receipt_{orderNumber}.pdf");

        }

        private List<CartItemDTO> getItems(int idUser)
        {
            var user =  StrikeballContext.Instance.Users
                .FirstOrDefault(u => u.IdUser == idUser);

            

            var cart =  StrikeballContext.Instance.Carts
                .FirstOrDefault(a => a.IdUser == idUser);

            

            var list =  StrikeballContext.Instance.Cartitems
                .Where(a => a.CartId == cart.IdCart)
                .Select(c => new CartItemDTO
                {
                    IdCartItem = c.IdCartItem,
                    CartId = c.CartId,
                    GoodId = c.GoodId,
                    Amount = (int)c.Amount,
                    ImageGood = c.Good.ImageGood,
                    NameGood = c.Good.NameGood,
                    Price = (decimal)c.Good.Price,
                    Category = c.Good.IdCategoryNavigation.NameCategories
                })
                .ToList();
            if (list.Count() == 0)
            {
                return list;
            }
            foreach (var item in list)
            {
                var good = StrikeballContext.Instance.Goods
                    .FirstOrDefault(g => g.IdGood == item.GoodId);

                if (good == null)
                    throw new Exception($"Товар с ID {item.GoodId} не найден.");

                int newAmount = (int)good.AmountOnStorage - item.Amount;

                if (newAmount < 0)
                    throw new Exception(
                        $"На складе недостаточно товара: \"{good.NameGood}\".\n" +
                        $"На складе: {good.AmountOnStorage}, требуется: {item.Amount}"
                    );

                
                good.AmountOnStorage = newAmount;
            }
            var order = new Order
            {
                IdUser = idUser,
                DateOrder = DateOnly.FromDateTime(DateTime.Now)
            };

            StrikeballContext.Instance.Orders.Add(order);
            StrikeballContext.Instance.SaveChanges();

            var listForOrder = StrikeballContext.Instance.Cartitems
                    .Where(a => a.CartId == cart.IdCart)
                    .Select(c => new OrderItem
                    {
                        GoodId = c.GoodId,
                        Amount = (int)c.Amount,
                        IdOrder = order.IdOrder
                    })
                    .ToList();

            StrikeballContext.Instance.OrderItems.AddRange(listForOrder);
            StrikeballContext.Instance.Cartitems
                .RemoveRange(StrikeballContext.Instance.Cartitems.Where(a => a.CartId == cart.IdCart));


            StrikeballContext.Instance.SaveChangesAsync();
            return list;
        }

    }
}
