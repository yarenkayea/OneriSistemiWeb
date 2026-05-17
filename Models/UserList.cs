namespace OneriSistemi.Models
{
    public class UserList
    {
        public int UserListId { get; set; }
        public int UserId { get; set; }
        public int ContentId { get; set; }
        public string Status { get; set; }
        public bool IsFavorite { get; set; }
        public int Score { get; set; }

        public User User { get; set; }
        public Content Content { get; set; }
    }
}
