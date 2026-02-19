    using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Strikeball.Api.DTO;
using StrikeBall.Core.Model;
using System;
namespace ApiStr
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoodController : ControllerBase
    {
        private readonly StrikeballContext _db = new();




        [HttpGet]
        public async Task<ActionResult<List<Good>>> GetGoods()
        {
            StrikeballContext context = new();

            var goods = await context.Goods.Include(good => good.IdCategoryNavigation).Where(u=> u.Active == true).ToListAsync();
            return Ok(goods);
        }

        [HttpGet("manufacturers")]
        public async Task<ActionResult<List<Good>>> GetManufacturers()
        {
            var goods = await _db.Goods.ToListAsync();
            var manufacturers = goods
                        .Select(g => g.NameProdGood)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .Distinct()
                        .ToList();
            return Ok(manufacturers);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<List<Good>>> GetCategoties()
        {
            var categories = _db.Categories.Select(a => a.NameCategories).ToList();
            return Ok(categories);
        }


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
                Price = model.Price,
                Active = model.Active,
                ImageGood = model.Photo,
                AmountOnStorage = model.AmountOnStorage,
                
            };

            _db.Goods.Add(good);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGood), new { id = good.IdGood }, good);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGood(int id, [FromBody] UpdateGoodRequest model)
        {
            var good = await _db.Goods.FindAsync(id);
            if (good == null)
                return NotFound();

            good.NameGood = model.Name;
            good.IdCategory = model.CategoryId;
            good.NameProdGood = model.Manufacturer;
            good.Material = model.Material;
            good.DescriptionGood = model.Description;
            good.Price = model.Price;
            good.AmountOnStorage = model.AmountOnStorage;
            good.Active = model.Active;

            if (model.Photo != null && model.Photo.Length > 0)
                good.ImageGood = model.Photo;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Товар обновлён" });
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGood(int id)
        {
            var good = await _db.Goods.FindAsync(id);
            if (good == null) return NotFound();

            _db.Goods.Remove(good);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Товар удалён" });
        }



        [HttpGet("filter")]
        public IActionResult GetFilteredGoods(string? category, decimal? min, decimal? max)
        {
            var query = _db.Goods.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(g => g.IdCategoryNavigation.NameCategories == category);

            

            if (min.HasValue)
                query = query.Where(g => g.Price >= min.Value);

            if (max.HasValue)
                query = query.Where(g => g.Price <= max.Value);

            

            return Ok(query.ToList());
        }
    }
}
