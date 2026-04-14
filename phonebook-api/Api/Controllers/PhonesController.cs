using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Application.Services;

namespace phonebook_api.Api.Controllers
{
    [ApiController]
    [Route("api")]
    public class PhonesController : ControllerBase
    {
        private readonly PhoneService _phoneService;

        public PhonesController(PhoneService phoneService)
        {
            _phoneService = phoneService;
        }

        [HttpGet("contacts/{contactId:long}/phones")]
        [Authorize(Roles = "USER,ADMIN")]
        public async Task<IActionResult> GetByContact(long contactId)
        {
            try
            {
                var phones = await _phoneService.GetByContactIdAsync(contactId);
                return Ok(phones);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 404,
                    error = ex.Message
                });
            }
        }

        [HttpPost("contacts/{contactId:long}/phones")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(long contactId, [FromBody] CreatePhoneRequest request)
        {
            try
            {
                var created = await _phoneService.CreateAsync(contactId, request);
                return Ok(created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 400,
                    error = ex.Message
                });
            }
        }

        [HttpPut("phones/{phoneId:long}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Update(long phoneId, [FromBody] UpdatePhoneRequest request)
        {
            try
            {
                var updated = await _phoneService.UpdateAsync(phoneId, request);
                if (updated == null)
                {
                    return NotFound(new
                    {
                        timestamp = DateTime.UtcNow,
                        status = 404,
                        error = "Телефон не найден"
                    });
                }

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 400,
                    error = ex.Message
                });
            }
        }

        [HttpDelete("phones/{phoneId:long}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(long phoneId)
        {
            var deleted = await _phoneService.DeleteAsync(phoneId);
            if (!deleted)
            {
                return NotFound(new
                {
                    timestamp = DateTime.UtcNow,
                    status = 404,
                    error = "Телефон не найден"
                });
            }

            return NoContent();
        }
    }
}