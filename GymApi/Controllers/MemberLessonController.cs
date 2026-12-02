using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;
        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }
        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson(MemberLessonDTO dto)
        {
            try
            {
                Guid memberId = Guid.Parse(dto.MemberId);
                Guid lessonId = Guid.Parse(dto.LessonId);

                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == memberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId);

                if (member.Lessons.Any(l => l.Id == lessonId))
                {
                    return StatusCode(409, "A tag már hozzá van rendelve.");
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { message = "Sikeres hozzárendelés.", result = member });
            }
            catch (Exception)
            {
                return StatusCode(400, "Hiba történt.");
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(MemberLessonDTO dto)
        {
            try
            {
                Guid memberId = Guid.Parse(dto.MemberId);
                Guid lessonId = Guid.Parse(dto.LessonId);

                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == memberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId);

                if (!member.Lessons.Any(l => l.Id == lessonId))
                {
                    return StatusCode(409, "A tag nem rendelkezik ezzel a leckével.");
                }

                member.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { message = "Sikeres törlés.", result = member });
            }
            catch (Exception)
            {
                return StatusCode(404, "Hiba történt.");
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).ToListAsync();
                return StatusCode(201, new { message = "Sikeres lekérés.", result = members });

            }
            catch (Exception)
            {
                return StatusCode(404, "Hiba történt.");
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(string id)
        {
            try
            {
                Guid memberId = Guid.Parse(id);
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == memberId);
                return StatusCode(201, new { message = "Sikeres lekérés.", result = member });
            }
            catch (Exception)
            {
                return StatusCode(404, "Hiba történt.");
            }
        }
    }
}
