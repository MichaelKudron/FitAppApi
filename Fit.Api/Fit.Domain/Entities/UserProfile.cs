using Fit.Domain.Entities;

public class UserProfile
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public decimal Height { get; set; } // w cm
    public decimal Weight { get; set; } // w kg
    public string FitnessLevel { get; set; } // Beginner, Intermediate, Advanced

    // Relacje
    public int UserId { get; set; }
    public User User { get; set; }
}