namespace OneriSistemi.Models
{
    public class Comment
    {
        public int CommentId { get; set; }

        public int UserId { get; set; }
        public int ContentId { get; set; }

        public string CommentText { get; set; }

        public User User { get; set; }
        public Content Content { get; set; }
    }
}