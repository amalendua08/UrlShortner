using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class UrlItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string OriginalUrl { get; set; }

        public string? ShortCode { get; set; } 
        public string? UserId { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}