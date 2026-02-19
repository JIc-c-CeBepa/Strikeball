using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Strikeball.Model;
using System;
namespace ApiStr
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodController : ControllerBase
    {
        private readonly StrikeballContext _db;

        public GoodController(StrikeballContext db)
        {
            _db = db;
        }

        // 📌 Получить список товаров
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Good>>> GetGoods()
        {
            var goods = await _db.Goods
                .Select(g => new Good
                {
                    IdGood = g.IdGood,
                    NameGood = g.NameGood,
                    IdCategory = g.IdCategory,
                    NameProdGood = g.NameProdGood,
                    Material = g.Material,
                    DescriptionGood = g.DescriptionGood,
                    Price = g.Price
                })
                .ToListAsync();

            return Ok(goods);
        }

        // 📌 Получить товар по Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Good>> GetGood(int id)
        {
            var g = await _db.Goods.FindAsync(id);
            if (g == null) return NotFound();

            return Ok(new Good
            {
                IdGood = g.IdGood,
                NameGood = g.NameGood,
                IdCategory = g.IdCategory,
                NameProdGood = g.NameProdGood,
                Material = g.Material,
                DescriptionGood = g.DescriptionGood,
                Price = g.Price
            });
        }

        // 📌 Добавить новый товар
        [HttpPost]
        public async Task<IActionResult> CreateGood([FromBody] CreateGoodRequest model)
        {
            var good = new Good
            {
                NameGood = model.Name,
                IdCategory = model.CategoryId,
                NameProdGood = model.Manufacturer,
                Material = model.Material,
                DescriptionGood = model.Description,
                Price = model.Price
            };

            _db.Goods.Add(good);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGood), new { id = good.IdGood }, good);
        }

        // 📌 Обновить товар
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGood(int id, [FromBody] UpdateGoodRequest model)
        {
            var good = await _db.Goods.FindAsync(id);
            if (good == null) return NotFound();

            good.NameGood = model.Name;
            good.IdCategory = model.CategoryId;
            good.NameProdGood = model.Manufacturer;
            good.Material = model.Material;
            good.DescriptionGood = model.Description;
            good.Price = model.Price;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Товар обновлён" });
        }

        // 📌 Удалить товар
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGood(int id)
        {
            var good = await _db.Goods.FindAsync(id);
            if (good == null) return NotFound();

            _db.Goods.Remove(good);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Товар удалён" });
        }
    }
}
