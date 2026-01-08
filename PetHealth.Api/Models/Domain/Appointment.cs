using System.ComponentModel.DataAnnotations.Schema;

namespace PetHealth.Api.Models.Domain
{// Represents a visit/appointment of a pet to a veterinarian
    public class Appointment
    {
        public int Id { get; set; }
       
        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; }
       
        public int PetId { get; set; }
        public Pet Pet { get; set; }
        public DateTime AppointmentDate { get; set; } = DateTime.UtcNow;
    }
}
