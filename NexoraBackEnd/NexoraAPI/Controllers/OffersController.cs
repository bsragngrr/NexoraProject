using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoraAPI.Data;
using NexoraAPI.Models;

namespace NexoraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OfferController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var offers = await _context.Offers
                .Include(o => o.FromUser)
                .Include(o=>o.Share)
                .ToListAsync();

            return Ok(offers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var offer = await _context.Offers
                .Include(o => o.FromUser)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offer == null)
                return NotFound("Teklif bulunamadı.");

            return Ok(offer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Offer model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Geçersiz bilgi girdiniz.");

            _context.Offers.Add(model);
            await _context.SaveChangesAsync();

            return Ok("Teklif başarıyla oluşturuldu.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Offer model)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer == null)
                return NotFound("Teklif bulunamadı.");

            offer.Title = model.Title;
            offer.Price = model.Price;
            offer.Status = model.Status;
            offer.Description = model.Description;

            await _context.SaveChangesAsync();
            return Ok("Teklif başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer == null)
                return NotFound("Teklif bulunamadı.");

            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
            return Ok("Teklif başarıyla silindi.");
        }
    }
}
