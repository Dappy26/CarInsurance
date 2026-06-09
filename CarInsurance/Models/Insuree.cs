using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarInsurance.Models
{
    public class Insuree
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string EmailAddress { get; set; }
        public required DateTime DateOfBirth { get; set; } = DateTime.UtcNow;
        public int CarYear { get; set; }
        public required string CarMake { get; set; }
        public required string CarModel { get; set; }
        public bool DUI { get; set; }
        public int SpeedingTickets { get; set; }
        public required bool HasFullCoverage { get; set; }
        public decimal Quote { get; set; }
    }
}
