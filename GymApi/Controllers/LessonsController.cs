using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDTO dto)
        {
            try
            {
                Lesson lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level
                };
                _context.Lessons.Add(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { message = "Az óra létrejött.", result = lesson });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpGet("allLessons")]
        public async Task<IActionResult> AllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                return Ok(new { message = "Sikeres lekérés.", result = lessons });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpGet("ById")]
        public async Task<IActionResult> ById(string id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == Guid.Parse(id));
                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Az óra nem található." });
                }
                return Ok(new { message = "Sikeres lekérés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpPut("updateLesson")]
        public async Task<IActionResult> UpdateLesson(string id, UpdateLessonDTO dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == Guid.Parse(id));
                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Az óra nem található." });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();
                return Ok(new { message = "Sikeres frissítés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt.", result = ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(string id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == Guid.Parse(id));
                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Az óra nem található." });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Sikeres törlés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt.", result = ex.Message });
            }
        }
    }
}
