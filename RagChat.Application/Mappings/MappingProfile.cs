using AutoMapper;
using RagChat.Application.Models;
using RagChat.Domain.Entities;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();

        CreateMap<Document, DocumentDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()));

        CreateMap<ChatSession, ChatSessionDto>();

        CreateMap<ChatMessage, ChatMessageDto>()
            .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => src.Sender.ToString()));

        CreateMap<Notification, NotificationDto>();
    }
}