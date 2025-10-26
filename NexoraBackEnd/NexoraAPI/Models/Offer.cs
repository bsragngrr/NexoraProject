using System.ComponentModel.DataAnnotations;

namespace NexoraAPI.Models
{
    public class Offer
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Onay Bekliyor";

        //  Hangi paylaşıma ait
        public int ShareId { get; set; }
        public Share? Share { get; set; }

        // Teklifi yapan kullanıcı
        public int FromUserId { get; set; }
        public User? FromUser { get; set; }
    }
}
