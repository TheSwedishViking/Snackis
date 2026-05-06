namespace Snackis.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        // Navigation property - one Category has many TextData
        public ICollection<TextData> TextDatas { get; set; } = new List<TextData>();
    }
}
