using Microsoft.AspNetCore.Mvc;
using WorldRank.Application.Repositories;

namespace WorldRank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayersController : ControllerBase
    {
        private readonly IPlayerRepository _players;

        public PlayersController(IPlayerRepository players) => _players = players;

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var result = _players.GetAllPlayers()
                    .ToList();

                if (result.Count == 0)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{playerId:int}")]
        public IActionResult GetPlayerById(int playerId)
        {
            try
            {
                var player =  _players.FindPlayer(playerId);

                if (player is null)
                    return NotFound();

                return Ok(player);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
