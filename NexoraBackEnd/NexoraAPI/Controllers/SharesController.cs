using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoraAPI.Data;
using NexoraAPI.Models;

namespace NexoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SharesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SharesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shares = await _db.Shares.Include(s => s.Owner).Include(s=>s.Comments). ToListAsync();

            return Ok(shares);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var share = await _db.Shares.Include(s => s.Owner).Include(s => s.Comments).FirstOrDefaultAsync(s=>s.Id == id);

            if(share == null)
                return NotFound("Paylaşım bulunamadı");
            return Ok(share);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Share model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Geçersiz bilgi girdiniz");
            _db.Shares.Add(model);
            await _db.SaveChangesAsync();
            return Ok("Paylaşım eklendi");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Share model)
        {
            var share = await _db.Shares.FindAsync(id);
            if (share == null)
                return NotFound("Paylaşım bulunamadı.");
            share.Title = model.Title;
            share.Description = model.Description;
            share.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            return Ok("Paylaşım başarıyla güncellendi.");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var share = await _db.Shares.FindAsync(id);
            if (share == null)
                return NotFound("Paylaşım bulunamadı");

            _db.Shares.Remove(share);
            await _db.SaveChangesAsync();
            return Ok("Paylaşım silindi");
        }
    }
}
