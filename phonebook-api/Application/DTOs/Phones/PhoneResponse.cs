namespace phonebook_api.Application.DTOs.Phones
{
    public class PhoneResponse
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public long ContactId { get; set; }
        public long PhoneTypeId { get; set; }
    }
}