using Microsoft.EntityFrameworkCore;
using PetHealth.Api.Data;
using PetHealth.Api.Models.Domain;
using PetHealth.Api.Services.Interfaces;

namespace PetHealth.Api.Services
{
    public class VisitService : IVisitService
    {
        private readonly AppDbContext dbContext;

        public VisitService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateVisitAsync(int veterinarianId, List<int> petIds)
        {
            if (!await dbContext.Veterinarians.AnyAsync(v => v.Id == veterinarianId))
            {
                throw new Exception("Invalid veterinarian ID");
            }

            var visits = petIds.Select(petId => new Appointment
            {
                VeterinarianId = veterinarianId,
                PetId = petId
            }).ToList();

            await dbContext.Appointments.AddRangeAsync(visits);
            await dbContext.SaveChangesAsync();
        }
        //public async Task GetVatAsync(Guid veterinarianId)
        //{
        //    if (!await dbContext.Veterinarians.AnyAsync(v => v.Id == veterinarianId))
        //    {
        //        throw new Exception("Invalid veterinarian ID");
        //    }

        //    var vatDetails = from v in dbContext.Veterinarians
        //                     join visit in dbContext.Visits on v.Id equals visit.VeterinarianId
        //                     where v.Id == veterinarianId
        //                     select new
        //                     {
        //                         VeterinarianName = v.Name,
        //                         VisitId = visit.Id,
        //                         PetId = visit.PetId,
        //                         VisitDate = visit.VisitDate
        //                     };

        //    return vatDetails;

        //}
    }
}
