namespace OneriSistemi.Models
{
    public class Content
    {
        public int ContentId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string ContentType { get; set; }
        public int ReleaseYear { get; set; }
        public decimal AverageScore { get; set; }
        public int CategoryId { get; set; }

        public Category Category { get; set; }
        public bool IsApproved { get; set; } = false;
        public int? UserId { get; set; }
        public User User { get; set; }
    }
}