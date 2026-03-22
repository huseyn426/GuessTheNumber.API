namespace GuessTheNumber.API.Models
{
    public class Game
    {
        public Guid Id { get; set; }

        public int SecretNumber { get; set; }

        public int Attempts { get; set; }
    }
}
