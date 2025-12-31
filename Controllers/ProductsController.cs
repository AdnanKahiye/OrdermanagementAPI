using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   // Controllers/ProductsController.cs
using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Caching.Memory;
    using OrderManagement.Dtos;
    using OrderManagement.modles;

    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public ProductsController(AppDbContext db, IMapper mapper, IMemoryCache cache)
        { _db = db; _mapper = mapper; _cache = cache; }

        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 30)]
        public async Task<IEnumerable<ProductDto>> Get()
        {
            return await _cache.GetOrCreateAsync("products:list", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
                var list = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
                return _mapper.Map<List<ProductDto>>(list);
            })!;
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (p is null) return NotFound();
            return _mapper.Map<ProductDto>(p);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            var entity = _mapper.Map<Product>(dto);
            _db.Products.Add(entity);
            await _db.SaveChangesAsync();
            _cache.Remove("products:list");
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<ProductDto>(entity));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            var p = await _db.Products.FindAsync(id);
            if (p is null) return NotFound();
            p.Name = dto.Name; p.Price = dto.Price; p.Stock = dto.Stock;
            await _db.SaveChangesAsync();
            _cache.Remove("products:list");
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p is null) return NotFound();
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
            _cache.Remove("products:list");
            return NoContent();
        }
    }

}
