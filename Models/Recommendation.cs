namespace OneriSistemi.Models
{
    public class Recommendation
    {
        public int RecommendationId { get; set; }
        public int ContentId { get; set; }
        public int RecommendedContentId { get; set; }

        public Content Content { get; set; }
    }
}
