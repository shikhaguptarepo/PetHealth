namespace PetHealth.Api.Models.Domain
{
    public class Vaccination
    {
        public int VaccinationId { get; set; }
        public int PetId { get; set; }

        public string VaccineName { get; set; } = null!;
        public DateTime VaccinationDate { get; set; }
        public DateTime NextDueDate { get; set; }

        // Navigation
        public Pet Pet { get; set; } = null!;
    }

}
