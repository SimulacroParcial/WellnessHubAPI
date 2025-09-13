namespace WellnessHub.API.Models;
// estructura del programa para workouts
public class Workout
{
    public int Id { get; set; }
    public string User { get; set; } = null!;
    public DateTime SessionDate { get; set; }
    public string Exercise { get; set; } = null!;
    public int? DurationMinutes { get; set; }
    public string? Intensity { get; set; } // low/medium/high
    public int? CaloriesBurned { get; set; }
}