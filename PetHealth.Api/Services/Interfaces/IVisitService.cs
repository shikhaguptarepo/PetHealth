namespace PetHealth.Api.Services.Interfaces
{
    public interface IVisitService
    {
        Task CreateVisitAsync(int veterinarianId, List<int> petIds);
       // Task GetVisitAsync(Guid veterinarianId);
    }
}
