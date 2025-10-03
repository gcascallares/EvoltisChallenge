using Domain.Models.Common;

namespace Domain.Models
{
    public class Address : Audit
    {
        public int Id { get; set; }
        public string Street { get; set; }
        public int Number { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int UserId { get; set; }
    }
}
