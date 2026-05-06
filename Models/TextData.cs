namespace Snackis.Models
{
    public class TextData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PostId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public int CategoryId { get; set; }


        public Category Category { get; set; } = null!;

    }
}
