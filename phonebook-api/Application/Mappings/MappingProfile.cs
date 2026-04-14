using AutoMapper;
using phonebook_api.Application.DTOs.Contacts;
using phonebook_api.Application.DTOs.Phones;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Contact
            CreateMap<Contact, ContactResponse>();
            CreateMap<CreateContactRequest, Contact>();
            CreateMap<UpdateContactRequest, Contact>();

            // Phone
            CreateMap<Phone, PhoneResponse>();
            CreateMap<CreatePhoneRequest, Phone>();
            CreateMap<UpdatePhoneRequest, Phone>();
        }
    }
}