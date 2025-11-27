using Fit.Domain.Entities;
namespace Fit.Domain.Entities
{
    public class MuscleGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } // Chest, Back, Legs, etc.
        public string Description { get; set; }

        // Relacje
        public ICollection<Exercise> Exercises { get; set; }
    }
}