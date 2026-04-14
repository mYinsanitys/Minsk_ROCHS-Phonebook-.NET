using System.Numerics;

namespace phonebook_api.Domain.Entities
{
    public class Contact
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? Email { get; set; }

        public List<Phone> Phones { get; set; } = new();
    }
}