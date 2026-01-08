using System.ComponentModel.DataAnnotations.Schema;

namespace PetHealth.Api.Models.Domain
{
    public class Pet
    {
        public int PetId { get; set; }
        public string Name { get; set; }

        public string Type { get; set; } 
        public string Breed { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        [ForeignKey("Owner")]
        public int OwnerId { get; set; }

        public DateTime CreatedDate { get; set; }
        public User Owner { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
        public ICollection<Vaccination> Vaccinations { get; set; } = new List<Vaccination>();
       // public ICollection<Pet> Pets { get; set; }
    }
}
