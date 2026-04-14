using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Application.Services;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api/contacts")]
    public class ContactsController : ControllerBase
    {
        private readonly ContactService _contactService;

        public ContactsController(ContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpGet]
        [Authorize(Roles = "USER,ADMIN")]
        public async Task<IActionResult> GetAll()
        {
            var contacts = await _contactService.GetAllAsync();
            return Ok(contacts);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "USER,ADMIN")]
        public async Task<IActionResult> GetById(long id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            if (contact == null)
                return NotFound(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 404,
                    error = "Контакт не найден"
                });

            return Ok(contact);
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create([FromBody] CreateContactRequest request)
        {
            var created = await _contactService.CreateAsync(request);
            return Ok(created);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateContactRequest request)
        {
            var updated = await _contactService.UpdateAsync(id, request);
            if (updated == null)
                return NotFound(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 404,
                    error = "Контакт не найден"
                });

            return Ok(updated);
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _contactService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 404,
                    error = "Контакт не найден"
                });

            return NoContent();
        }
    }
}