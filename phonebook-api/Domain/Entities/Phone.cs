namespace phonebook_api.Domain.Entities
{
    public class Phone
    {
        public long Id { get; set; }
        public string Number { get; set; } = string.Empty;

        public long ContactId { get; set; }
        public Contact? Contact { get; set; }

        public long PhoneTypeId { get; set; }
        public PhoneType? PhoneType { get; set; }
    }
}