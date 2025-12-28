namespace BookLore.API.Models.DTOs.Generals
{
    public class BookRecommendation
    {
        public Book? Book { get; set; }
        public double SimilarityScore { get; set; }
    }
}
