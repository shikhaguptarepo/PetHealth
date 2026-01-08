namespace PetHealth.Api.Models.Domain
{
    public class MedicalRecord
    {
        public int MedicalRecordId { get; set; }
        public int PetId { get; set; }
        public int VetId { get; set; }

        public string Diagnosis { get; set; }
        public string Treatment { get; set; }
        public string Prescription { get; set; }
        public DateTime VisitDate { get; set; }

        // Navigation
        public Pet Pet { get; set; } = null!;
        public Veterinarian Vet { get; set; } = null!;
    }

}
