using System.ComponentModel.DataAnnotations;

namespace sticky_note.Models
{
    public class StickyNote
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
        public string Shape { get; set; }
        public string FontType { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
