using System.Numerics;

namespace phonebook_api.Domain.Entities
{
    public class PhoneType
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Phone> Phones { get; set; } = new();
    }
}