using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoraAPI.Data;
using NexoraAPI.Models;

namespace NexoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public CommentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _db.Comments.Include(c => c.User).Include(c => c.Share).ToListAsync();
            return Ok(comments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _db.Comments.Include(c => c.User).Include(c => c.Share).FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound("Yorum bulunamadı");
            return Ok(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Comment model)
        {
            if (ModelState.IsValid)
                return BadRequest("Geçersiz bilgi girdiniz.");

            _db.Comments.Add(model);
            await _db.SaveChangesAsync();
            return Ok("Yorum eklendi.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Comment model)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment == null)
                return NotFound("Yorum bulunamadı.");

            comment.Text = model.Text;
            await _db.SaveChangesAsync();
            return Ok("Yorum güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment == null)
                return NotFound("Yorum bulunamadı.");

            _db.Comments.Remove(comment);
            await _db.SaveChangesAsync();
            return Ok("Yorum silindi.");
        }
    }
}
