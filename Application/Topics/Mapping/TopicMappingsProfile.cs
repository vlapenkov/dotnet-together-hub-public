using Application.Topics.Dtos;
using AutoMapper;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Topics.Mapping;

public class TopicMappingProfile : Profile
{
    public TopicMappingProfile()
    {

        // Обязательно: TopicId -> Guid
        CreateMap<TopicId, Guid>()
            .ConvertUsing(src => src.Value);

        // LocationDto -> Location (Value Object)
        CreateMap<LocationDto, Location>()
            .ConstructUsing(src => Location.Of(src.City, src.Street));

        // Location -> LocationDto
        CreateMap<Location, LocationDto>();

        // Topic -> TopicResponseDto
        CreateMap<Topic, TopicResponseDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
        .ForMember(d => d.Users, o => o.MapFrom(s => s.Users));
      

        // CreateTopicDto -> Topic (через фабричный метод Topic.Create)
        CreateMap<CreateTopicDto, Topic>()
            .ConstructUsing((src, ctx) => Topic.Create(
                TopicId.Of(Guid.NewGuid()),
                src.Title,
                src.EventStart,
                src.Summary,
                src.TopicType,
                ctx.Mapper.Map<Location>(src.Location)))
            .ForAllMembers(opt => opt.Ignore());

        // UpdateTopicDto -> Topic (маппинг на существующую сущность)
        CreateMap<UpdateTopicDto, Topic>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Summary, opt => opt.MapFrom(src => src.Summary))
            .ForMember(dest => dest.TopicType, opt => opt.MapFrom(src => src.TopicType))
            .ForMember(dest => dest.EventStart, opt => opt.MapFrom(src => src.EventStart))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src =>
                Location.Of(src.Location.City, src.Location.Street)))
            .ForMember(dest => dest.Id, opt => opt.MapFrom((src, dest) => dest.Id));
        //.ForAllOtherMembers(opt => opt.Ignore());


        CreateMap<Relationship, UserProfileDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id.Value))           // Id пользователя
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.CurrentUser.UserName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.CurrentUser.Email))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));
    }
}