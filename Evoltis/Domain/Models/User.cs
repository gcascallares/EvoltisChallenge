using Domain.Models.Common;

namespace Domain.Models
{
    public class User : Audit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public Address? Address { get; set; }   
    }
}
