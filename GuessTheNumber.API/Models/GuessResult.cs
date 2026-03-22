namespace GuessTheNumber.API.Models
{
    public class GuessResult
    {
        public string Result { get; set; }
        public int Attempts { get; set; }
        public bool Finished { get; set; }
    }
}
