using AutoMapper;
using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Application.Services
{
    public class ContactService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ContactService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ContactResponse>> GetAllAsync()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return _mapper.Map<List<ContactResponse>>(contacts);
        }

        public async Task<ContactResponse?> GetByIdAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            return contact == null ? null : _mapper.Map<ContactResponse>(contact);
        }

        public async Task<ContactResponse> CreateAsync(CreateContactRequest request)
        {
            var contact = _mapper.Map<Contact>(request);

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return _mapper.Map<ContactResponse>(contact);
        }

        public async Task<ContactResponse?> UpdateAsync(long id, UpdateContactRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
                return null;

            _mapper.Map(request, contact);

            await _context.SaveChangesAsync();

            return _mapper.Map<ContactResponse>(contact);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
                return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

/*
 * ручной

        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ContactResponse>> GetAllAsync()
        {
            return await _context.Contacts
                .Select(c => new ContactResponse
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    MiddleName = c.MiddleName,
                    LastName = c.LastName,
                    Email = c.Email
                })
                .ToListAsync();
        }

        public async Task<ContactResponse?> GetByIdAsync(long id)
        {
            return await _context.Contacts
                .Where(c => c.Id == id)
                .Select(c => new ContactResponse
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    MiddleName = c.MiddleName,
                    LastName = c.LastName,
                    Email = c.Email
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ContactResponse> CreateAsync(CreateContactRequest request)
        {
            var contact = new Contact
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                MiddleName = contact.MiddleName,
                LastName = contact.LastName,
                Email = contact.Email
            };
        }

        public async Task<ContactResponse?> UpdateAsync(long id, UpdateContactRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return null;

            contact.FirstName = request.FirstName;
            contact.MiddleName = request.MiddleName;
            contact.LastName = request.LastName;
            contact.Email = request.Email;

            await _context.SaveChangesAsync();

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                MiddleName = contact.MiddleName,
                LastName = contact.LastName,
                Email = contact.Email
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null) return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return true;
        }

*/