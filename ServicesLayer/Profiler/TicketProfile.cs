using ApiDtos.Ticket;
using AutoMapper;
using DataModels.Models;

namespace ServicesLayer.Profiler;

public class TicketProfile :Profile
{
    public TicketProfile()
    {
        CreateMap<Ticket,TicketDto>()
            .ForMember(src=>src.Title,dest=>dest.MapFrom(dest=>dest.Title))
            .ForMember(src=>src.Description,dest=>dest.MapFrom(dest=>dest.Description))
            .ReverseMap();
        CreateMap<Ticket,TicketAddDto>()
            .ForMember(src => src.Title, dest => dest.MapFrom(dest => dest.Title))
            .ForMember(src => src.Description, dest => dest.MapFrom(dest => dest.Description))
            .ReverseMap();
    }
}
