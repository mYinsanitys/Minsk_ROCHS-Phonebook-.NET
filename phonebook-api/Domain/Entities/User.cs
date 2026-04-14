namespace phonebook_api.Domain.Entities
{
    public class User
    {
        public long Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool Enabled { get; set; }

        public long RoleId { get; set; }
        public Role? Role { get; set; }
    }
}