namespace PetHealth.Api.Models.Domain
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role {  get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedDate { get; set; }

        //Navigation properties
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
