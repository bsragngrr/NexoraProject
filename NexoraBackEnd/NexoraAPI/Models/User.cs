using NexoraAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace NexoraAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required,MaxLength(30)]
        public string UserName { get; set; } = null!;
        [Required,EmailAddress, MaxLength(80)]
        public string Email { get; set; } = null!;
        [Required, MaxLength(30)]
        public string Password { get; set; } = null!;
        [MaxLength(30)]
        public string? FullName { get; set; }
        [MaxLength(30)]
        public string? Role { get; set; } 
        public bool IsApproved { get; set; } = false;

        public ICollection<Share> Shares { get; set; } = new List<Share>();
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
