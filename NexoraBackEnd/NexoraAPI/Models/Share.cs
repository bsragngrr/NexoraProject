using System.ComponentModel.DataAnnotations;

namespace NexoraAPI.Models
{
    public class Share
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }


        public int OwnerId { get; set; }
        public User? Owner { get; set; }

        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
