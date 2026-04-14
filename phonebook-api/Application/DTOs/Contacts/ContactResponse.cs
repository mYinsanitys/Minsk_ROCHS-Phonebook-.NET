namespace phonebook_api.Application.DTOs.Contacts
{
    public class ContactResponse
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}