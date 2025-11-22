using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FavoritesService.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FavoritesController : ControllerBase
    {
        private readonly IDatabase _redis;
        public FavoritesController(IConnectionMultiplexer redis)
        {
            _redis = redis.GetDatabase();
        }
        // GET: api/<FavoritesService>
        [HttpGet("liked")]
        public async Task<IActionResult> GetUserLikedSongs()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var key = $"favorites:{userId}";
            var liked = await _redis.SetMembersAsync(key);

            // Convert RedisValue[] to list of strings
            var result = liked.Select(x => x.ToString()).ToList();

            return Ok(result);
        }


        // GET api/<FavoritesService>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<FavoritesService>
        [HttpPost("favorite/{songId}")]
        public async Task<IActionResult> AddFavorite(int songId)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _redis.SetAddAsync($"favorites:{userId}", songId);
            return Ok();
        }


        // PUT api/<FavoritesService>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<FavoritesService>/removeFavorite/{songId}
        [HttpDelete("removeFavorite/{songId}")]
        public async Task<IActionResult> RemoveFavorite(int songId)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            // Remove from Redis set
            var removed = await _redis.SetRemoveAsync($"favorites:{userId}", songId);

            if (!removed)
                return NotFound(new { message = "Song was not in favorites." });

            return Ok(new { message = "Song removed from favorites." });
        }

    }
}
