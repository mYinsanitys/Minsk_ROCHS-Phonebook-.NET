using AutoMapper;
using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Domain.Entities;
using phonebook_api.Infrastructure.Data;

namespace phonebook_api.Application.Services
{
    public class PhoneService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PhoneService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PhoneResponse>> GetByContactIdAsync(long contactId)
        {
            var contactExists = await _context.Contacts.AnyAsync(c => c.Id == contactId);
            if (!contactExists)
                throw new InvalidOperationException("Контакт не найден");

            var phones = await _context.Phones
                .Where(p => p.ContactId == contactId)
                .ToListAsync();

            return _mapper.Map<List<PhoneResponse>>(phones);
        }

        public async Task<PhoneResponse> CreateAsync(long contactId, CreatePhoneRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
                throw new InvalidOperationException("Контакт не найден");

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            var phone = _mapper.Map<Phone>(request);
            phone.ContactId = contactId;

            _context.Phones.Add(phone);
            await _context.SaveChangesAsync();

            return _mapper.Map<PhoneResponse>(phone);
        }

        public async Task<PhoneResponse?> UpdateAsync(long phoneId, UpdatePhoneRequest request)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return null;

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            _mapper.Map(request, phone);

            await _context.SaveChangesAsync();

            return _mapper.Map<PhoneResponse>(phone);
        }

        public async Task<bool> DeleteAsync(long phoneId)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return false;

            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PhoneType>> GetPhoneTypesAsync()
        {
            return await _context.PhoneTypes.ToListAsync();
        }
    }
}
/*

        private readonly AppDbContext _context;

        public PhoneService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PhoneResponse>> GetByContactIdAsync(long contactId)
        {
            var contactExists = await _context.Contacts.AnyAsync(c => c.Id == contactId);
            if (!contactExists)
                throw new InvalidOperationException("Контакт не найден");

            return await _context.Phones
                .Where(p => p.ContactId == contactId)
                .Select(p => new PhoneResponse
                {
                    Id = p.Id,
                    Number = p.Number,
                    ContactId = p.ContactId,
                    PhoneTypeId = p.PhoneTypeId
                })
                .ToListAsync();
        }

        public async Task<PhoneResponse> CreateAsync(long contactId, CreatePhoneRequest request)
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == contactId);
            if (contact == null)
                throw new InvalidOperationException("Контакт не найден");

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            var phone = new Phone
            {
                Number = request.Number,
                ContactId = contactId,
                PhoneTypeId = request.PhoneTypeId
            };

            _context.Phones.Add(phone);
            await _context.SaveChangesAsync();

            return new PhoneResponse
            {
                Id = phone.Id,
                Number = phone.Number,
                ContactId = phone.ContactId,
                PhoneTypeId = phone.PhoneTypeId
            };
        }

        public async Task<PhoneResponse?> UpdateAsync(long phoneId, UpdatePhoneRequest request)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return null;

            var phoneTypeExists = await _context.PhoneTypes.AnyAsync(t => t.Id == request.PhoneTypeId);
            if (!phoneTypeExists)
                throw new InvalidOperationException("Тип телефона не найден");

            phone.Number = request.Number;
            phone.PhoneTypeId = request.PhoneTypeId;

            await _context.SaveChangesAsync();

            return new PhoneResponse
            {
                Id = phone.Id,
                Number = phone.Number,
                ContactId = phone.ContactId,
                PhoneTypeId = phone.PhoneTypeId
            };
        }

        public async Task<bool> DeleteAsync(long phoneId)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.Id == phoneId);
            if (phone == null)
                return false;

            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PhoneType>> GetPhoneTypesAsync()
        {
            return await _context.PhoneTypes.ToListAsync();
        }
 
*/