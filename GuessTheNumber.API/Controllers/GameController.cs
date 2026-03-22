using GuessTheNumber.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GuessTheNumber.API.Controllers
{
    public class GameController : ControllerBase
    {
        private readonly GameService _gameService;

        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }

        [HttpPost("start")]
        public IActionResult Start()
        {
            var gameId = _gameService.StartGame();

            return Ok(new { gameId });
        }

        [HttpPost("guess")]
        public IActionResult Guess(Guid gameId, int number)
        {
            var result = _gameService.Guess(gameId, number);

            return Ok(result);
        }


    }
}
