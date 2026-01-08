namespace PetHealth.Api.Models.Domain
{
    public class Veterinarian
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public string Specialization { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}
