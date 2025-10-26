using System.ComponentModel.DataAnnotations;

namespace NexoraAPI.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Text { get; set; } = null!;

        public DateTime CreatedDate { get; set; } = DateTime.Now; 


        public int ShareId { get; set; }
        public Share? Share { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
