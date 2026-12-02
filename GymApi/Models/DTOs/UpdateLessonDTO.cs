namespace GymApi.Models.DTOs
{
    public class UpdateLessonDTO
    {
        public string Name { get; set; } = null!;

        public string Trainer { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
    }
}
