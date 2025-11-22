using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicService.API.DTO;
using MusicService.API.Helpers;
using MusicService.Models;
using MusicService.Service.Abstracts;
using System.Security.Claims;
using System.Security.Cryptography.Xml;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MusicService.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MusicController : ControllerBase
    {
        private readonly IArtistService _artistService;
        private readonly ISongService _songService;
        private readonly IWebHostEnvironment _env;

        public MusicController(ISongService songService,IArtistService artistService, IWebHostEnvironment env)
        {
            _artistService = artistService;
            _songService = songService;
            _env = env; 
        }

        // GET: api/<MusicController>
        [HttpGet("getRecentSongs")]
        public async Task<IActionResult> Get()
        {
            try { 
            var songs =await _songService.GetAllAsync();
            var songDtoList=new List<SongGetDto>();
            foreach (var item in songs)
            {
                var artistName=await _artistService.GetArtistDebutNameAsync(item.ArtistId); 
                songDtoList.Add(new SongGetDto 
                {Id=item.Id,
                    CoverPath=item.CoverPath,
                    MusicPath=item.MusicPath,
                    Description=item.Description,
                    Title=item.Title,
                    CreatedDate=item.CreatedDate,
                ArtistName=artistName,
                isLiked=item.IsLiked,
                });
            }

            return Ok(new {status_code=200, message = "success" ,data=songDtoList});
            }
            catch (Exception ex) { return Ok(new { status_code = 500, message = ex.Message }); }
        } 
       

        // GET api/<MusicController>/5
        [HttpGet("getUserMusic")]
        public async Task<IActionResult>GetUserMusic()
        {

            try
            {
                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var songs = await _songService.GetAllAsync(u=>u.Artist.UserId==userId);
                var dtoList=new List<SongGetDto>();
                foreach (var item in songs)
                {
                    dtoList.Add(new SongGetDto
                    {
                        ArtistName = await _artistService.GetArtistDebutNameAsync(item.ArtistId),
                        CoverPath = item.CoverPath,
                        MusicPath=item.MusicPath,
                        Description=item.Description,
                        Title=item.Title,
                        CreatedDate=item.CreatedDate,
                        isLiked = item.IsLiked,
                        
                        Id=item.Id,
                    });
                }


            return Ok(new {data=dtoList});
            }
            catch(Exception ex){
                return Ok(new { status_code = 500, message = ex.Message });
            }
        }

        [HttpPost("createSong")]
        public async Task<IActionResult> Post([FromBody] SongPostDto dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.CoverPath) || string.IsNullOrEmpty(dto.MusicPath))
                    return BadRequest("Both music and cover URLs are required.");

                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var artist = await _artistService.GetAsync(u => u.UserId == userId);

                var song = new Song
                {
                    ArtistId = artist.Id,
                    Title = dto.Title,
                    Description = dto.Description,
                    CoverPath = dto.CoverPath,
                    MusicPath = dto.MusicPath,
                    CreatedDate = DateTime.Now,
                    IsLiked=false,
                };

                await _songService.AddAsync(song);

                return Ok(new { status_code = 200 });
            }
            catch (Exception ex)
            {
                return Ok(new { status_code = 500, message = ex.Message });
            }
        }



        // PUT api/<MusicController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<MusicController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _songService.DeleteAsync(id);
                return Ok(new {status_code=200,message="Song deleted!"});    

            }
            catch (Exception ex) { return Ok(new { status_code = 500, message = ex.Message }); }


        }

        [HttpPost("getLikedDetails")]
        public async Task<IActionResult> GetLikedDetails([FromBody] List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                    return Ok(new List<object>());

                // Convert strings → int
                var intIds = ids.Select(int.Parse).ToList();

                var result = new List<LikedMusicDto>();

                foreach (var id in intIds)
                {
                    var music = await _songService.GetByIdAsync(id);
                    if (music != null)
                        result.Add(new LikedMusicDto
                        {
                            Id= id,
                            ArtistName=await _artistService.GetArtistDebutNameAsync(music.ArtistId),
                            CoverPath=music.CoverPath,
                            MusicPath=music.MusicPath,
                            CreatedDate=music.CreatedDate,
                            Description=music.Description,
                            Title=music.Title,
                        isLiked=music.IsLiked,
                        
                        });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpPost("likePost/{songId}")]////finish this
        public async Task<IActionResult> LikePost(int songId)
        {
            try
            {
                var song= await _songService.GetByIdAsync(songId);
                if (song == null) return NotFound();
                song.IsLiked = true;
                await _songService.UpdateAsync(song);
                return Ok(new{message="Post Added to Liked Posts!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        
        [HttpDelete("unlikePost/{songId}")]
        public async Task<IActionResult> UnlikePost(int songId)
        {
            try
            {
                var song= await _songService.GetByIdAsync(songId);
                if (song == null) return NotFound();
                song.IsLiked = false;
                await _songService.UpdateAsync(song);
                return Ok(new{message="Post Removed from Liked Posts!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> GetSongDetails(int id)
        {
            try
            {
                var song = await _songService.GetByIdAsync(id);

                if (song == null)
                    return NotFound(new { message = "Song not found" });

                var artistName = await _artistService.GetArtistDebutNameAsync(song.ArtistId);

                var dto = new SongDetailsDto
                {
                    Id = song.Id,
                    CoverPath = song.CoverPath,
                    MusicPath = song.MusicPath,
                    Title = song.Title,
                    Description = song.Description,
                    CreatedDate = song.CreatedDate,
                    ArtistName = artistName,
                    IsLiked = song.IsLiked
                };

                return Ok(new { status_code = 200, data = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { status_code = 500, error = ex.Message });
            }
        }

    }
}
