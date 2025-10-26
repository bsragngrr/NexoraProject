using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexoraAPI.Data;
using NexoraAPI.Models;

namespace NexoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User model)
        {
            if (model == null)
                return BadRequest("Kayıt geçersiz olmuştur!.Lütfen daha sonra tekrar deneyiniz.");

            // Aynı e-posta sistemde var mı?
            var userCheck = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email);

            if (userCheck != null)
            {
                if (!userCheck.IsApproved)
                    return BadRequest("Bu e-posta zaten kayıtlı, admin onayı bekleniyor.");
                else
                    return BadRequest("Bu e-posta ile sistemde zaten onaylı bir hesap bulunuyor.");
            }

            model.IsApproved = false; // Kayıt onay 
            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            return Ok("Kayıt başarılı! Hesabınız admin tarafından onaylandıktan sonra aktif hale gelecektir.");
        }

 
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User model)
        {
            if (model == null)
                return BadRequest("Geçersiz istek.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);

            if (user == null)
                return Unauthorized("E-posta veya parola hatalı.");

            if (!user.IsApproved)
                return BadRequest("Hesabınız henüz yönetici tarafından onaylanmadı.");

            return Ok($"Hoş geldiniz, {user.FullName ?? user.Email}!");
        }

        // Admin Onay Kısmı
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            user.IsApproved = true;
            await _context.SaveChangesAsync();

            return Ok($"Kullanıcı {user.FullName ?? user.Email} başarıyla onaylandı.");
        }
    }
}
