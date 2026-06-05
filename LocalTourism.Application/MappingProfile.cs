using AutoMapper;
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.DTOs.Booking;
using LocalTourism.Domain.Entities;

namespace LocalTourism.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<Payment, PaymentDTO>().ReverseMap();


            CreateMap<Payment, CreatePaymentDTO>().ReverseMap();
            CreateMap<Payment, PaymentUpdateStatusDTO>().ReverseMap();



            CreateMap<Booking, BookingDTO>().ReverseMap();
            CreateMap<BookingDetail, BookingDetailDTO>().ReverseMap();
            CreateMap<Service, ServiceDTO>()
    .ForMember(dest => dest.CategoryId,
        opt => opt.MapFrom(src => src.ServiceCategory != null
            ? src.ServiceCategory.Id
            : src.ServiceCategoryId))
    .ForMember(dest => dest.CategoryName,
        opt => opt.MapFrom(src => src.ServiceCategory != null
            ? src.ServiceCategory.CategoryName
            : "Chưa phân loại"))
    .ForMember(dest => dest.IsBookingEnabled,
        opt => opt.MapFrom(src => src.ServiceCategory != null
            ? src.ServiceCategory.IsBookingEnabled
            : false))
    .ForMember(dest => dest.BusinessName,
        opt => opt.MapFrom(src => src.BusinessProfile != null
            ? src.BusinessProfile.BusinessName
            : "N/A"));
            CreateMap<CreateServiceDTO, Service>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<ServiceOption, ServiceOptionDTO>();
            CreateMap<CreateServiceOptionDTO, ServiceOption>();


        }
    }
}