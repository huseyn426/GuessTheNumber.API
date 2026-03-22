namespace GuessTheNumber.API.Models
{
    public class Score
    {
        public int Id { get; set; }

        public string PlayerName { get; set; }

        public int Attempts { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
