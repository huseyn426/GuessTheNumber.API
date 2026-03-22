using GuessTheNumber.API.Models;

namespace GuessTheNumber.API.Services
{
    public class GameService
    {
        private readonly Dictionary<Guid, Game> _games = new();

        public Guid StartGame()
        {
            var game = new Game
            {
                Id = Guid.NewGuid(),
                SecretNumber = new Random().Next(1, 101),
                Attempts = 0
            };

            _games.Add(game.Id, game);

            return game.Id;
        }

        public GuessResult Guess(Guid gameId, int number)
        {
            var game = _games[gameId];
            game.Attempts++;

            if (number > game.SecretNumber)
                return new GuessResult { Result = "lower", Attempts = game.Attempts, Finished = false };

            if (number < game.SecretNumber)
                return new GuessResult { Result = "higher", Attempts = game.Attempts, Finished = false };

            return new GuessResult { Result = "correct", Attempts = game.Attempts, Finished = true };
        }
    }
}
